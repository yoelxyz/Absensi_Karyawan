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
    public partial class ReportLaporan : Form
    {
        private DataTable laporanData;


        public ReportLaporan(DataTable dt)
        {
            InitializeComponent();
            laporanData = dt;

        }

        private void ReportLaporan_Load(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=SistemKaryawanDB;Integrated Security=True";

            var ds = new AbsensiDataset();
            var dt = ds.Tables["AbsensiNamaKaryawan"];  // Pastikan nama DataTable di .xsd adalah AbsensiNamaKaryawan

            string query = "SELECT * FROM AbsensiNamaKaryawan";  // Query hanya ke tabel baru

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                da.Fill(dt);  // Mengisi dataset dari tabel baru
            }

            Report rpt = new Report();  // Pastikan report terhubung ke dataset yang sesuai
            rpt.SetDataSource(ds);
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Refresh();

        }

        }
}
