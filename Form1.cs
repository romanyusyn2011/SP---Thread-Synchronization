using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        private static readonly HashSet<char> PunctuationChars = new HashSet<char>
        {
            '.', ',', ';', ':', '–', '—', '‒', '…', '!', '?',
            '"', '\'', '«', '»', '(', ')', '{', '}', '[', ']', '<', '>', '/'
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = dialog.SelectedPath;
                }
            }
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            string directoryPath = txtFolderPath.Text;

            if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
            {
                MessageBox.Show("Select a valid directory!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] txtFiles = Directory.GetFiles(directoryPath, "*.txt");
            if (txtFiles.Length == 0)
            {
                MessageBox.Show("No .txt files found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lstFiles.Items.Clear();
            btnAnalyze.Enabled = false;

            Thread coordinatorThread = new Thread(() =>
            {
                TextStatistics totalStats = new TextStatistics();
                List<Thread> threads = new List<Thread>();

                foreach (string filePath in txtFiles)
                {
                    Thread thread = new Thread(() => AnalyzeFile(filePath, totalStats));
                    threads.Add(thread);
                    thread.Start();
                }

                foreach (Thread thread in threads)
                {
                    thread.Join();
                }

                Invoke(new Action(() =>
                {
                    lblWords.Text = $"Total Words: {totalStats.Words}";
                    lblLines.Text = $"Total Lines: {totalStats.Lines}";
                    lblPunctuation.Text = $"Total Punctuation: {totalStats.Punctuation}";
                    btnAnalyze.Enabled = true;
                }));
            });

            coordinatorThread.IsBackground = true;
            coordinatorThread.Start();
        }

        private void AnalyzeFile(string filePath, TextStatistics stats)
        {
            try
            {
                string[] lines = File.ReadAllLines(filePath);
                int lineCount = lines.Length;
                int wordCount = 0;
                int punctuationCount = 0;

                char[] wordSeparators = new char[] { ' ', '\t', '\r', '\n' };

                foreach (string line in lines)
                {
                    string[] words = line.Split(wordSeparators, StringSplitOptions.RemoveEmptyEntries);
                    wordCount += words.Length;

                    foreach (char c in line)
                    {
                        if (PunctuationChars.Contains(c))
                        {
                            punctuationCount++;
                        }
                    }
                }

                stats.AddInterlocked(wordCount, lineCount, punctuationCount);

                string info = $"{Path.GetFileName(filePath)} -> Words: {wordCount}, Lines: {lineCount}, Punctuation: {punctuationCount}";
                Invoke(new Action(() => lstFiles.Items.Add(info)));
            }
            catch (Exception ex)
            {
                Invoke(new Action(() => lstFiles.Items.Add($"Error ({Path.GetFileName(filePath)}): {ex.Message}")));
            }
        }
    }

    public class TextStatistics
    {
        private int _words;
        private int _lines;
        private int _punctuation;
        private readonly object _lockObj = new object();

        public int Words
        {
            get { lock (_lockObj) return _words; }
            set { lock (_lockObj) _words = value; }
        }

        public int Lines
        {
            get { lock (_lockObj) return _lines; }
            set { lock (_lockObj) _lines = value; }
        }

        public int Punctuation
        {
            get { lock (_lockObj) return _punctuation; }
            set { lock (_lockObj) _punctuation = value; }
        }

        public void AddInterlocked(int words, int lines, int punctuation)
        {
            Interlocked.Add(ref _words, words);
            Interlocked.Add(ref _lines, lines);
            Interlocked.Add(ref _punctuation, punctuation);
        }

        public void AddWithMonitor(int words, int lines, int punctuation)
        {
            bool lockTaken = false;
            try
            {
                Monitor.Enter(_lockObj, ref lockTaken);
                _words += words;
                _lines += lines;
                _punctuation += punctuation;
            }
            finally
            {
                if (lockTaken)
                {
                    Monitor.Exit(_lockObj);
                }
            }
        }
    }
}
