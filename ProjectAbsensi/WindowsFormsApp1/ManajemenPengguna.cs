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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.VisualBasic;

namespace WindowsFormsApp1
{
    public partial class ManajemenPengguna : Form
    {
        private object selectedUserId = null;

        private DBClient dbClient; // Declare DBClient

        public ManajemenPengguna()
        {
            InitializeComponent();
            dbClient = new DBClient(); // Initialize DBClient
            int totalUsers = dbClient.GetTotalUsers();
           
           
            timer1.Interval = 1000; // 1 detik
            timer1.Tick += timer1_Tick;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label4.Text = DateTime.Now.ToString("HH:mm:ss");
            label7.Text = $" ({dbClient.GetTotalUsers()})";
            label13.Text= DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

   

     

            private void button6_Click(object sender, EventArgs e)
            {
                 SaveData();
            // Kosongkan textBox setelah data disimpan
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            
            

            // Tampilkan pemberitahuan
            MessageBox.Show("Data berhasil diinput!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void SaveData()
        {
            string name = textBox3.Text;
            string username = textBox1.Text; // Get username from textBox1
            string password = textBox2.Text; // Get password from textBox2
            string role = comboBox2.SelectedItem.ToString(); // Get role from comboBox2

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (role == "Karyawan")
            {
                dbClient.AddKaryawan(username, password, name); // Pass name as a separate parameter
            }
            else if (role == "Admin")
            {
                dbClient.AddAdmin(username, password, name); // Pass name as a separate parameter
            }
            else
            {
                MessageBox.Show("Invalid role selected.");
            }
        }
     

        // Example method to demonstrate database interaction
        private void LoadUserData()
        {
            DataTable userData = dbClient.GetAllEmployees(); // Example method call
            // Use the DataTable to populate UI components, e.g., a DataGridView
        }
        private void CheckData()
        {
            string selectedType = comboBox1.SelectedItem?.ToString(); // Null-safe check

            DataTable data;

            if (selectedType == "Karyawan")
            {
                data = dbClient.GetKaryawanData();
            }
            else if (selectedType == "Admin")
            {
                data = dbClient.GetAdminData();
            }
            else
            {
                // Gabungkan semua data jika pilihan tidak valid atau belum dipilih
                DataTable karyawanData = dbClient.GetKaryawanData();
                DataTable adminData = dbClient.GetAdminData();

                // Asumsikan struktur tabel sama (jumlah dan nama kolom sama)
                karyawanData.Merge(adminData);
                data = karyawanData;
            }

            dataGridView1.DataSource = data;
        }
        private void button5_Click(object sender, EventArgs e)
        {
            CheckData();
            MessageBox.Show("Berikut Data User.");
        }

        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the row index is valid
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Assuming the first column contains the unique identifier for the record
                    var id = dataGridView1.Rows[e.RowIndex].Cells[0].Value;

                    // Call a method to delete the record from the database
                    dbClient.DeleteRecord(id);

                    // Remove the row from the DataGridView
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DashboardAdmin Dashboard = new DashboardAdmin();
            Dashboard.Show();
            this.Hide();

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Absensi Absensi = new Absensi();
            Absensi.Show();
            this.Hide();

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Laporan lap = new Laporan();
            lap.Show();
            this.Hide();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 Form = new Form1();
            Form.Show();
            this.Hide();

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

        private void button7_Click(object sender, EventArgs e)
        {
            // 1. Minta ID pengguna
            string id = Interaction.InputBox("Masukkan ID pengguna yang ingin diupdate:", "Input ID");

            if (string.IsNullOrWhiteSpace(id)) return;

            // 2. Tanya mau update apa?
            DialogResult choice = MessageBox.Show("Pilih data yang ingin diubah:\nYes = Nama\nNo = Username\nCancel = Password",
                                                  "Pilih Kolom",
                                                  MessageBoxButtons.YesNoCancel);

            string column = "";
            string newValue = "";

            if (choice == DialogResult.Yes)
            {
                column = "Nama";
                newValue = Interaction.InputBox("Masukkan nama baru:", "Update Nama");
            }
            else if (choice == DialogResult.No)
            {
                column = "Username";
                newValue = Interaction.InputBox("Masukkan username baru:", "Update Username");
            }
            else if (choice == DialogResult.Cancel)
            {
                column = "Password";
                newValue = Interaction.InputBox("Masukkan password baru:", "Update Password");
            }
            else
            {
                return; // User canceled
            }

            // 3. Jalankan update
            string query = $"UPDATE Karyawan SET {column} = @value WHERE Id = @id";
            var parameters = new Dictionary<string, object>
    {
        { "@value", newValue },
        { "@id", id }
    };

            int result = dbClient.ExecuteNonQuery(query, parameters);

            if (result > 0)
            {
                MessageBox.Show("Data berhasil diupdate!", "Sukses");
                LoadKaryawanData();
            }
            else
            {
                MessageBox.Show("Update gagal atau ID tidak ditemukan.", "Gagal");
            }
        }
        private void LoadKaryawanData()
        {
            DataTable dt = dbClient.GetKaryawanData(); // ambil data dari DB
            dataGridView1.DataSource = dt;             // tampilkan di DataGridView
        }
    }
}