using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class LoginKaryawan : Form
    {
        private DBClient dbClient; // Declare DBClient
        private int idKaryawan = -1;

        public LoginKaryawan()
        {
            InitializeComponent();
            dbClient = new DBClient(); // Initialize DBClient
            timer1.Interval = 1000; // 1 detik
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            // Handle tab page click event
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label5.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            label8.Text = DateTime.Now.ToString("HH:mm:ss");
            label9.Text = DateTime.Now.ToString("HH:mm:ss");
            label12.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Form = new Form1();
            Form.Show();
            this.Hide();
        }

        // Example method to demonstrate database interaction
        private void LoadKaryawanData()
        {
            DataTable karyawanData = dbClient.GetAllEmployees(); // Example method call
            // Use the DataTable to populate UI components, e.g., a DataGridView
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string username = textBox3.Text.Trim();
            string password = textBox4.Text.Trim();

            string checkUserQuery = "SELECT Id FROM Karyawan WHERE Username = @username AND Password = @password";
            var parameters = new Dictionary<string, object>
    {
        { "@username", username },
        { "@password", password }
    };

            DataTable result = dbClient.ExecuteQuery(checkUserQuery, parameters);

            if (result.Rows.Count > 0)
            {
                int karyawanId = Convert.ToInt32(result.Rows[0]["Id"]);
                DateTime now = DateTime.Now;
                string tanggal = now.ToString("yyyy-MM-dd");
                string jam = now.ToString("HH:mm:ss");
                string NamaKaryawan = now.ToString();

                string insertToAbsensiNamaKaryawan = @"
    INSERT INTO AbsensiNamaKaryawan (NamaKaryawan, Tanggal, JamMasuk)
    VALUES (@nama, @tanggal, @jamMasuk)
";

                // Cek apakah sudah absen masuk hari ini
                string checkAbsensiQuery = "SELECT COUNT(*) FROM Absensi WHERE IdKaryawan = @id AND CONVERT(date, Tanggal) = CONVERT(date, GETDATE())";
                var checkParams = new Dictionary<string, object>

        {
            { "@id", karyawanId }
        };

                DataTable absensiResult = dbClient.ExecuteQuery(checkAbsensiQuery, checkParams);
                int alreadyAbsen = Convert.ToInt32(absensiResult.Rows[0][0]);

                if (alreadyAbsen == 0)
                {
                    // Belum absen, insert Absen Masuk
                    string insertQuery = "INSERT INTO Absensi (IdKaryawan, Tanggal, JamMasuk) VALUES (@id, @tanggal, @jamMasuk)";
                    string insertQuery1 = "INSERT INTO AbsensiNamaKaryawan (IdKaryawan,NamaKaryawan, Tanggal, JamMasuk) VALUES (@id,@NamaKaryawan, @tanggal, @jamMasuk)";
                    var insertParams = new Dictionary<string, object>
            {
                { "@id", karyawanId },
                { "@tanggal", now },
                { "@jamMasuk", TimeSpan.Parse(jam) },
                        {"NamaKaryawan", NamaKaryawan }
            };


                    int inserted = dbClient.ExecuteNonQuery(insertQuery, insertParams);
                    if (inserted > 0)
                    {
                        MessageBox.Show("Absen Masuk Success!!");
                    }
                    else
                    {
                        MessageBox.Show("Gagal menyimpan absen.");
                    }
                }
                else
                {
                    MessageBox.Show("Anda sudah absen masuk hari ini.");
                }
            }
            else
            {
                MessageBox.Show("Username atau Password salah!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            // Validasi login Karyawan
            string query = "SELECT Id FROM Karyawan WHERE Username = @username AND Password = @password COLLATE SQL_Latin1_General_CP1_CS_AS";
            var parameters = new Dictionary<string, object>
    {
        { "@username", username },
        { "@password", password }
    };

            DataTable result = dbClient.ExecuteQuery(query, parameters);

            if (result.Rows.Count == 1)
            {
                int idKaryawan = Convert.ToInt32(result.Rows[0]["Id"]);

                // Cek apakah sudah ada absen masuk hari ini
                string checkQuery = @"
            SELECT TOP 1 Id FROM Absensi 
            WHERE IdKaryawan = @idKaryawan 
              AND CAST(Tanggal AS DATE) = CAST(GETDATE() AS DATE)
              AND JamKeluar IS NULL
            ORDER BY Tanggal DESC";

                var checkParams = new Dictionary<string, object>
        {
            { "@idKaryawan", idKaryawan }
        };

                DataTable absensiData = dbClient.ExecuteQuery(checkQuery, checkParams);

                if (absensiData.Rows.Count == 1)
                {
                    int absensiId = Convert.ToInt32(absensiData.Rows[0]["Id"]);

                    // Update JamKeluar
                    string updateQuery = "UPDATE Absensi SET JamKeluar = @jamKeluar WHERE Id = @id";
                    var updateParams = new Dictionary<string, object>
            {
                { "@jamKeluar", DateTime.Now.ToString("HH:mm:ss") },
                { "@id", absensiId }
            };

                    dbClient.ExecuteNonQuery(updateQuery, updateParams);

                    MessageBox.Show("Absen keluar success!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Tidak ditemukan absen masuk hari ini atau sudah absen keluar.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Username atau Password salah!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormPengajuan_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbClient.GetKaryawanData();
                MessageBox.Show($"Received {dt.Rows.Count} rows from GetKaryawanData");

                if (dt != null && dt.Rows.Count > 0)
                {
                    comboBox2.DataSource = dt;
                    comboBox2.DisplayMember = "Nama";
                    comboBox2.ValueMember = "Id";

                    // Initialize comboBox1
                    comboBox1.Items.Clear();
                    comboBox1.Items.AddRange(new string[] { "Sakit", "Dinas", "Cuti" });
                }
                else
                {
                    MessageBox.Show("No data found in Karyawan table!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in Form_Load: {ex.Message}\nStack: {ex.StackTrace}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (comboBox2.SelectedValue == null)
                {
                    MessageBox.Show("Silahkan pilih karyawan terlebih dahulu!");
                    return;
                }

                if (string.IsNullOrEmpty(comboBox1.Text))
                {
                    MessageBox.Show("Silahkan pilih jenis izin!");
                    return;
                }

                if (dateTimePicker1.Value > dateTimePicker2.Value)
                {
                    MessageBox.Show("Tanggal awal tidak boleh lebih besar dari tanggal akhir!");
                    return;
                }

                // Get values
                int idKaryawan = Convert.ToInt32(comboBox2.SelectedValue);
                string jenisIzin = comboBox1.Text;
                DateTime tanggalAwal = dateTimePicker1.Value.Date;
                DateTime tanggalAkhir = dateTimePicker2.Value.Date;
                string keterangan = textBox5.Text;

                // Prepare query
                string query = @"INSERT INTO PengajuanIzin (IdKaryawan, JenisIzin, TanggalAwal, TanggalAkhir, Keterangan) 
                        VALUES (@id, @jenis, @awal, @akhir, @ket)";

                var parameters = new Dictionary<string, object>
        {
            { "@id", idKaryawan },
            { "@jenis", jenisIzin },
            { "@awal", tanggalAwal },
            { "@akhir", tanggalAkhir },
            { "@ket", keterangan }
        };

                // Execute query
                dbClient.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Pengajuan izin berhasil disimpan!");

                // Clear form
                comboBox2.SelectedIndex = -1;
                comboBox1.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                dateTimePicker2.Value = DateTime.Now;
                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saat menyimpan pengajuan: {ex.Message}");
            }
        }

        private void LoginKaryawan_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.Karyawan' table. You can move, or remove it, as needed.
            this.karyawanTableAdapter.Fill(this.dataSet1.Karyawan);

        }
        
        private void button5_Click(object sender, EventArgs e)
        {
            string username = textBox6.Text.Trim();
            string password = textBox7.Text.Trim();

            string query = "SELECT * FROM Karyawan WHERE Username = @username AND Password = @password";
            Dictionary<string, object> parameters = new Dictionary<string, object>
    {
        { "@username", username },
        { "@password", password }
    };

            DataTable result = dbClient.ExecuteQuery(query, parameters);

            if (result.Rows.Count == 1)
            {
                idKaryawan = Convert.ToInt32(result.Rows[0]["Id"]);
                MessageBox.Show("Login berhasil!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Username atau password salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (idKaryawan == -1)
            {
                MessageBox.Show("Silakan login terlebih dahulu dengan menekan tombol Check.");
                return;
            }

            string queryIzin = @"
        SELECT JenisIzin AS [Jenis Izin], 
               TanggalAwal AS [Tanggal Awal], 
               TanggalAkhir AS [Tanggal Akhir], 
               Keterangan,
               Status
        FROM PengajuanIzin 
        WHERE IdKaryawan = @id 
        ORDER BY TanggalAwal DESC";

            Dictionary<string, object> param = new Dictionary<string, object>
    {
        { "@id", idKaryawan }
    };

            dataGridView1.DataSource = dbClient.ExecuteQuery(queryIzin, param);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (idKaryawan == -1)
            {
                MessageBox.Show("Silakan login terlebih dahulu dengan menekan tombol Check.");
                return;
            }

            string queryAbsen = @"
        SELECT Tanggal, JamMasuk AS [Jam Masuk], JamKeluar AS [Jam Keluar]
        FROM Absensi 
        WHERE IdKaryawan = @id
        ORDER BY Tanggal DESC";

            Dictionary<string, object> param = new Dictionary<string, object>
    {
        { "@id", idKaryawan }
    };

            dataGridView1.DataSource = dbClient.ExecuteQuery(queryAbsen, param);

        }
    }
}