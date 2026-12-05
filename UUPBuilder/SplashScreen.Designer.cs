namespace UUPBuilder
{
    partial class SplashScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SplashScreen));
            programNameLbl = new Label();
            loadingProgBar = new ProgressBar();
            loadingStatusLbl = new Label();
            iconBox = new PictureBox();
            versionLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)iconBox).BeginInit();
            SuspendLayout();
            // 
            // programNameLbl
            // 
            programNameLbl.AutoSize = true;
            programNameLbl.Font = new Font("Segoe UI Semibold", 42F, FontStyle.Bold, GraphicsUnit.Point, 0);
            programNameLbl.ForeColor = Color.White;
            programNameLbl.Location = new Point(180, 45);
            programNameLbl.Name = "programNameLbl";
            programNameLbl.Size = new Size(325, 74);
            programNameLbl.TabIndex = 0;
            programNameLbl.Text = "UUPBuilder";
            // 
            // loadingProgBar
            // 
            loadingProgBar.Location = new Point(40, 280);
            loadingProgBar.MarqueeAnimationSpeed = 50;
            loadingProgBar.Name = "loadingProgBar";
            loadingProgBar.Size = new Size(720, 20);
            loadingProgBar.TabIndex = 1;
            // 
            // loadingStatusLbl
            // 
            loadingStatusLbl.AutoSize = true;
            loadingStatusLbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loadingStatusLbl.ForeColor = Color.LightGray;
            loadingStatusLbl.Location = new Point(36, 255);
            loadingStatusLbl.Name = "loadingStatusLbl";
            loadingStatusLbl.Size = new Size(147, 19);
            loadingStatusLbl.TabIndex = 2;
            loadingStatusLbl.Text = "Loading components...";
            // 
            // iconBox
            // 
            iconBox.Image = Properties.Resources.logo256;
            iconBox.Location = new Point(40, 40);
            iconBox.Name = "iconBox";
            iconBox.Size = new Size(128, 128);
            iconBox.SizeMode = PictureBoxSizeMode.Zoom;
            iconBox.TabIndex = 3;
            iconBox.TabStop = false;
            // 
            // versionLabel
            // 
            versionLabel.AutoSize = true;
            versionLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            versionLabel.ForeColor = Color.DarkGray;
            versionLabel.Location = new Point(190, 120);
            versionLabel.Name = "versionLabel";
            versionLabel.Size = new Size(99, 21);
            versionLabel.TabIndex = 4;
            versionLabel.Text = "Version 1.0.0";
            // 
            // SplashScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 330);
            Controls.Add(versionLabel);
            Controls.Add(iconBox);
            Controls.Add(loadingStatusLbl);
            Controls.Add(loadingProgBar);
            Controls.Add(programNameLbl);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SplashScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SplashScreen";
            Load += SplashScreen_Load;
            ((System.ComponentModel.ISupportInitialize)iconBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label programNameLbl;
        private PictureBox iconBox;
        private Label versionLabel;
        public ProgressBar loadingProgBar;
        public Label loadingStatusLbl;
    }
}