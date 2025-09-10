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
    public partial class Form1 : Form
    {
        private DBClient dbClient; // Declare DBClient

        public Form1()
        {
            InitializeComponent();
            dbClient = new DBClient(); // Initialize DBClient
            timer1.Interval = 1000; // 1 detik
            timer1.Tick += timer1_Tick;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoginAdmin loginForm = new LoginAdmin();
            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginKaryawan loginForm = new LoginKaryawan();
            loginForm.Show();
            this.Hide();
        }

        private void LoadEmployees()
        {
            DataTable employees = dbClient.GetAllEmployees();
            // Use the DataTable to populate UI components, e.g., a DataGridView
        }
    }
}