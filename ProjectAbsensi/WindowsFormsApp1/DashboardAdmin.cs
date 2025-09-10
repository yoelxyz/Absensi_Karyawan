using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace WindowsFormsApp1
{
    public partial class DashboardAdmin : Form
    {
        private DBClient dbClient; // Declare DBClient

        public DashboardAdmin()
        {
            InitializeComponent();
            dbClient = new DBClient(); // Initialize DBClient
            timer1.Interval = 1000; // 1 detik
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label5.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            label4.Text = DateTime.Now.ToString("HH:mm:ss");
            label6.Text = $"({dbClient.GetJumlahKaryawanAbsen()})";
            label12.Text = $" ({dbClient.GetTotalKaryawan()})";
        }

        private void chart1_Click(object sender, EventArgs e)
        {
            // Handle chart click event
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int totalKaryawan = dbClient.GetTotalKaryawan();
            int karyawanAbsen = dbClient.GetJumlahKaryawanAbsen();
            int belumAbsen = totalKaryawan - karyawanAbsen;

            // Bersihkan chart sebelum menambahkan data baru
            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.Titles.Add("Data Kehadiran Hari Ini");

            // Tambah series
            var series = chart1.Series.Add("Jumlah");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            // Tambah data ke chart
            series.Points.AddXY("Total Karyawan", totalKaryawan);
            series.Points.AddXY("Karyawan Absen", karyawanAbsen);
            series.Points.AddXY("Belum Absen", belumAbsen); // opsional

            // Tambahkan warna jika perlu
            series.Points[0].Color = Color.SkyBlue;
            series.Points[1].Color = Color.Red;
            series.Points[2].Color = Color.Orange;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ManajemenPengguna Manajemen = new ManajemenPengguna();
            Manajemen.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Absensi Absensi = new Absensi();
            Absensi.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Laporan lap = new Laporan();
            lap.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Form1 Form = new Form1();
            Form.Show();
            this.Hide();
        }

        // Example method to demonstrate database interaction
        private void LoadDashboardData()
        {
            DataTable dashboardData = dbClient.GetAllEmployees(); // Example method call
            // Use the DataTable to populate UI components, e.g., a DataGridView
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            RoundPanel(panel3, 20);
        }
        private void RoundPanel(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            panel.Region = new Region(path);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            RoundPanel(panel2, 20);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            RoundPanel(panel4, 20);

        }
    }

}