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
    public partial class LoginAdmin : Form
    {
        private DBClient dbClient; // Declare DBClient

        public LoginAdmin()
        {
            InitializeComponent();
            dbClient = new DBClient(); // Initialize DBClient
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick_1;
            timer1.Start();

            timer2.Interval = 1000; // 1 detik
            timer2.Tick += timer2_Tick;
            timer2.Start();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            label1.Left -= 2;

            if (label1.Right < 0)
            {
                label1.Left = this.Width;
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            label5.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 Form = new Form1();
            Form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            string query = "SELECT * FROM Admin WHERE Username = @username AND Password = @password";
            var parameters = new Dictionary<string, object>()
    {
        { "@username", username },
        { "@password", password }
    };

            DataTable result = dbClient.ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
            {
                // Login berhasil
                LoadingAnimation loading = new LoadingAnimation();
                loading.Show();
                this.Hide();
            }
            else
            {
                // Login gagal
                MessageBox.Show("Username atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Example method to demonstrate database interaction
        private void LoadAdmins()
        {
            DataTable admins = dbClient.GetAllEmployees(); // Example method call
            // Use the DataTable to populate UI components, e.g., a DataGridView
        }

     
    }
}