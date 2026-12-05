using Schneegans.Unattend;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace UUPBuilder
{
    public partial class SplashScreen : Form
    {
        private int WM_NCHITTEST = 0x84;
        private int HT_CAPTION = 0x2;

        private ProgramStartupManager initManager;

        public SplashScreen()
        {
            InitializeComponent();

            initManager = new ProgramStartupManager(this, false);
        }

        public void ResetProgressBar()
        {
            SuspendLayout();

            Size sz = loadingProgBar.Size;
            Point loc = loadingProgBar.Location;
            int marqueeSpeed = loadingProgBar.MarqueeAnimationSpeed;

            this.Controls.Remove(loadingProgBar);

            loadingProgBar.Dispose();
            loadingProgBar = new ProgressBar();
            loadingProgBar.Location = loc;
            loadingProgBar.MarqueeAnimationSpeed = marqueeSpeed;
            loadingProgBar.Name = "loadingProgBar";
            loadingProgBar.Size = sz;
            loadingProgBar.TabIndex = 1;

            this.Controls.Add(loadingProgBar);
            ResumeLayout(false);
            PerformLayout();
        }

        private async void SplashScreen_Load(object sender, EventArgs e)
        {
            if (initManager != null)
            {
                await initManager.Initialize();
            }
        }


        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_NCHITTEST)
                m.Result = (IntPtr)(HT_CAPTION);
        }
    }
}
