using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using ClosedXML.Excel;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;

namespace WindowsFormsApp1
{
    public partial class Absensi : Form
    {
        private DBClient dbClient; // Declare DBClient


        public Absensi()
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
            label6.Text = $"({dbClient.GetJumlahKaryawanAbsen()})";
            label5.Text = $"({dbClient.GetJumlahKaryawanKeluarHariIni()})";
            label11.Text = dbClient.GetJumlahPengajuanApprovedByJenis("Sakit").ToString();
            label17.Text = dbClient.GetJumlahPengajuanApprovedByJenis("Cuti").ToString();
            label18.Text = dbClient.GetJumlahPengajuanApprovedByJenis("Dinas").ToString();
        }





        // Example method to demonstrate database interaction
        private void LoadAbsensiData()
        {
            DataTable absensiData = dbClient.GetAllEmployees(); // Example method call
            // Use the DataTable to populate UI components, e.g., a DataGridView
        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            DashboardAdmin Dashboard = new DashboardAdmin();
            Dashboard.Show();
            this.Hide();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ManajemenPengguna Manajemen = new ManajemenPengguna();
            Manajemen.Show();
            this.Hide();

        }

        private void button4_Click_1(object sender, EventArgs e)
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

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView2.Rows[e.RowIndex];
                var id = row.Cells["Id"].Value;
                var nama = row.Cells["Nama"].Value.ToString();
                var status = row.Cells["Status"].Value.ToString();

                if (status == "Pending")
                {
                    DialogResult result = MessageBox.Show($"Setujui atau batalkan pengajuan dari {nama}?", "Konfirmasi", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                    string newStatus = "";
                    if (result == DialogResult.Yes)
                        newStatus = "Approved";
                    else if (result == DialogResult.No)
                        newStatus = "Cancelled";
                    else
                        return;

                    string query = "UPDATE PengajuanIzin SET Status = @status WHERE Id = @id";
                    var parameters = new Dictionary<string, object>
            {
                { "@status", newStatus },
                { "@id", id }
            };

                    dbClient.ExecuteNonQuery(query, parameters);
                    MessageBox.Show($"Pengajuan telah di-{newStatus.ToLower()}.");
                    LoadPengajuanData();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadPengajuanData();



        }
        private void LoadPengajuanData()
        {
            string query = @"
    SELECT 
        p.Id,
        k.Nama,
        p.JenisIzin,
        p.TanggalAwal,
        p.TanggalAkhir,
        p.Keterangan,
        p.Status
    FROM PengajuanIzin p
    INNER JOIN Karyawan k ON p.IdKaryawan = k.Id
    WHERE p.Status = 'Pending'
    ORDER BY p.TanggalAwal DESC";

            var parameters = new Dictionary<string, object>(); // Tidak ada parameter
            DataTable dt = dbClient.ExecuteQuery(query, parameters);
            dataGridView2.DataSource = dt;
        }

        private void button6_Click(object sender, EventArgs e)
        {

            string queryAbsen = @"
    SELECT 
        k.Nama AS [Nama Karyawan],
        a.Tanggal,
        a.JamMasuk,
        a.JamKeluar,
        CASE 
            WHEN a.JamMasuk IS NOT NULL AND a.JamKeluar IS NOT NULL 
            THEN CONVERT(varchar, DATEADD(SECOND, DATEDIFF(SECOND, a.JamMasuk, a.JamKeluar), 0), 108)
            ELSE 'Belum Lengkap'
        END AS [Durasi Kerja],
        CASE 
            WHEN a.JamMasuk IS NOT NULL AND a.JamKeluar IS NOT NULL 
            THEN CAST(ROUND(DATEDIFF(MINUTE, a.JamMasuk, a.JamKeluar) / 60.0 * 30000, 0) AS INT)
            ELSE 0
        END AS [Upah (Rp)]
    FROM Absensi a
    INNER JOIN Karyawan k ON a.IdKaryawan = k.Id
    ORDER BY a.Tanggal DESC";

            Dictionary<string, object> param = new Dictionary<string, object>();
            DataTable dt = dbClient.ExecuteQuery(queryAbsen, param);
            dataGridView2.DataSource = dt;

            DialogResult result = MessageBox.Show("Apakah Anda ingin export ke Excel?", "Konfirmasi Export", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SaveFileDialog sfd = new SaveFileDialog()
                {
                    Filter = "Excel Workbook|*.xlsx",
                    Title = "Simpan Laporan Excel"
                })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            using (XLWorkbook wb = new XLWorkbook())
                            {
                                wb.Worksheets.Add(dt, "Laporan Absensi");
                                wb.SaveAs(sfd.FileName);
                            }

                            MessageBox.Show("Data berhasil diexport ke Excel.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Gagal export ke Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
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

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            RoundPanel(panel3, 20);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            RoundPanel(panel4, 20);

        }


        public void ExportToExcel(DataTable dt, string filePath)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt, "Laporan");
                wb.SaveAs(filePath);
            }

            MessageBox.Show("Data berhasil diekspor ke Excel!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

     
        }
    } 

    



