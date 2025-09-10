using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace WindowsFormsApp1
{
    public partial class Laporan : Form
    {
        private DBClient dbClient; // Declare DBClient

        public Laporan()
        {
            InitializeComponent();
            dbClient = new DBClient(); // Initialize DBClient
            timer1.Interval = 1000; // 1 detik
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label4.Text = DateTime.Now.ToString("HH:mm:ss");
            label13.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }


        // Example method to demonstrate database interaction
        private void LoadLaporanData()
        {
            DataTable laporanData = dbClient.GetAllEmployees(); // Example method call
            // Use the DataTable to populate UI components, e.g., a DataGridView
        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            DashboardAdmin Dashboard = new DashboardAdmin();
            Dashboard.Show();
            this.Hide();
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 Form = new Form1();
            Form.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            string connectionString = "Data Source=LAPTOP-45V9P4TV\\SQLEXPRESS;" +
                                      "Initial Catalog=SistemKaryawanDB;" +
                                      "Integrated Security=true;" +
                                      "TrustServerCertificate=True";

            string query = @"
        SELECT A.IdKaryawan, A.Tanggal, A.JamKeluar, K.Nama
        FROM Absensi A
        INNER JOIN Karyawan K ON A.IdKaryawan = K.Id
        ORDER BY A.Tanggal DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            // Buka form ReportLaporan dan kirim DataTable
            ReportLaporan reportForm = new ReportLaporan(dt);
            reportForm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                dbClient.RefreshAbsensiNamaKaryawan();
                MessageBox.Show("Data berhasil di-refresh dan disinkronkan ke Laporan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal refresh data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }


        }
    
