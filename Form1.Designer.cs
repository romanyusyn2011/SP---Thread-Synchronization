namespace WinFormsApp3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnSelectFolder = new Button();
            txtFolderPath = new TextBox();
            btnAnalyze = new Button();
            lstFiles = new ListBox();
            lblWords = new Label();
            lblLines = new Label();
            lblPunctuation = new Label();
            SuspendLayout();

            txtFolderPath.Location = new Point(15, 15);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.ReadOnly = true;
            txtFolderPath.Size = new Size(340, 23);

            btnSelectFolder.Location = new Point(365, 14);
            btnSelectFolder.Name = "btnSelectFolder";
            btnSelectFolder.Size = new Size(95, 25);
            btnSelectFolder.Text = "Browse...";
            btnSelectFolder.Click += btnSelectFolder_Click;

            btnAnalyze.Location = new Point(470, 14);
            btnAnalyze.Name = "btnAnalyze";
            btnAnalyze.Size = new Size(95, 25);
            btnAnalyze.Text = "Analyze";
            btnAnalyze.Click += btnAnalyze_Click;

            lstFiles.Location = new Point(15, 50);
            lstFiles.Name = "lstFiles";
            lstFiles.Size = new Size(550, 229);

            lblWords.AutoSize = true;
            lblWords.Location = new Point(15, 295);
            lblWords.Text = "Total Words: 0";

            lblLines.AutoSize = true;
            lblLines.Location = new Point(200, 295);
            lblLines.Text = "Total Lines: 0";

            lblPunctuation.AutoSize = true;
            lblPunctuation.Location = new Point(380, 295);
            lblPunctuation.Text = "Total Punctuation: 0";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 330);
            Controls.Add(lblPunctuation);
            Controls.Add(lblLines);
            Controls.Add(lblWords);
            Controls.Add(lstFiles);
            Controls.Add(btnAnalyze);
            Controls.Add(btnSelectFolder);
            Controls.Add(txtFolderPath);
            Name = "Form1";
            Text = "Text Analyzer (Interlocked & Monitor)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSelectFolder;
        private TextBox txtFolderPath;
        private Button btnAnalyze;
        private ListBox lstFiles;
        private Label lblWords;
        private Label lblLines;
        private Label lblPunctuation;
    }
}
