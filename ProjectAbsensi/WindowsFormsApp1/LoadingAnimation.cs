using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class LoadingAnimation : Form
    {
        private Timer timer;
        private int waitTime = 3000; 

        public LoadingAnimation()
        {
            InitializeComponent();
            InitLoading();
        }

        private void InitLoading()
        {
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;

            // Set Label untuk menampilkan teks
            label1.Text = "Mohon tunggu..."; // Sesuaikan teks

            // Buat dan konfigurasi timer
            timer = new Timer();
            timer.Interval = waitTime;
            timer.Tick += timer1_Tick;
            timer.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer.Stop();
            // Setelah loading, buka FormUtama
            DashboardAdmin Dashboard = new DashboardAdmin();
            Dashboard.Show();
            this.Hide();
        }
    }
}
