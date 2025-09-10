using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;
using System.Data.Linq.Mapping;
using System.Windows.Forms;
using System.Drawing;

namespace WindowsFormsApp1
{
    internal class DBClient
    {
        private readonly string cs = "Data Source=LAPTOP-45V9P4TV\\SQLEXPRESS;" +
            "Initial Catalog=SistemKaryawanDB;" +
            "Integrated Security=true;" +
            "TrustServerCertificate=True";

        public void AddEmployee(Employee employee)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "INSERT INTO Employees (EmployeeId, Name, Position) " +
                               "VALUES (@id, @name, @position)";

                SqlCommand sqlCommand = new SqlCommand(query, conn);
                sqlCommand.Parameters.AddWithValue("@id", employee.EmployeeId);
                sqlCommand.Parameters.AddWithValue("@name", employee.Name);
                sqlCommand.Parameters.AddWithValue("@position", employee.Position);

                conn.Open();
                sqlCommand.ExecuteNonQuery();
            }
        }
        // Method to delete the record from the database
        public void DeleteRecord(object id)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "DELETE FROM Karyawan WHERE Id = @id"; // Adjust the query and table name
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public int GetTotalUsers()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "SELECT (SELECT COUNT(*) FROM Karyawan) + (SELECT COUNT(*) FROM Admin)";
                SqlCommand cmd = new SqlCommand(query, conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }

        public void UpdateEmployee(Employee employee)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = @"UPDATE Employees   
                        SET Name = @name,   
                            Position = @position   
                        WHERE EmployeeId = @id";

                SqlCommand sqlCommand = new SqlCommand(query, conn);
                sqlCommand.Parameters.AddWithValue("@id", employee.EmployeeId);
                sqlCommand.Parameters.AddWithValue("@name", employee.Name);
                sqlCommand.Parameters.AddWithValue("@position", employee.Position);

                conn.Open();
                sqlCommand.ExecuteNonQuery();
            }
        }

        public void DeleteEmployee(string employeeId)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "DELETE FROM Employees WHERE EmployeeId = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", employeeId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetAdminData()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Admin"; // Adjust the query as needed
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                adapter.Fill(ds);
                return ds.Tables[0];
            }
        }

        public DataTable GetKaryawanData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    string query = "SELECT Id, Nama, Username, Password FROM Karyawan ORDER BY Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                            // Add debug message
                            if (dt.Rows.Count > 0)
                            {
                                string firstRow = $"First row: Id={dt.Rows[0]["Id"]}, Nama={dt.Rows[0]["Nama"]}";
                                
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}\nConnection string: {cs}");
            }
            return dt;
        }
        public DataTable GetAllEmployees()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Employees";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                adapter.Fill(ds);
                return ds.Tables[0];
            }
        }

        public void AddAdmin(string username, string password, string name)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "INSERT INTO Admin (Username, Password) VALUES (@username, @password)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
               

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        // Untuk SELECT (misal: cek login, cek absen)
        public DataTable ExecuteQuery(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // Untuk INSERT/UPDATE/DELETE (misal: insert absensi)
        public int ExecuteNonQuery(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value);
                    }

                    conn.Open();
                    return cmd.ExecuteNonQuery(); // return jumlah baris yang terpengaruh
                }
            }
        }
        public DataTable GetNamaKaryawan()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT Id, Nama FROM Karyawan";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public void AddKaryawan(string username, string password, string name)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "INSERT INTO Karyawan (Username, Password, Nama) VALUES (@username, @password, @nama)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@nama", name);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public int GetJumlahKaryawanAbsen()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "SELECT COUNT(DISTINCT IdKaryawan) FROM Absensi WHERE CAST(Tanggal AS DATE) = CAST(GETDATE() AS DATE)";
                SqlCommand cmd = new SqlCommand(query, conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        public bool CheckAdminLogin(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM Admin WHERE Username = @username AND Password = @password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        public int GetTotalKaryawan()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Karyawan ";
                SqlCommand cmd = new SqlCommand(query, conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        public DataTable GetPengajuanIzinData()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT Id, Nama, Tanggal, Alasan, Status FROM PengajuanIzin ORDER BY Tanggal DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public int GetJumlahKaryawanKeluarHariIni()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = @"
            SELECT COUNT(DISTINCT IdKaryawan)
            FROM Absensi
            WHERE 
                CAST(Tanggal AS DATE) = CAST(GETDATE() AS DATE)
                AND JamKeluar IS NOT NULL";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }
        public int GetJumlahPengajuanApprovedByJenis(string jenisIzin)
        {
            string query = @"
        SELECT COUNT(*) 
        FROM PengajuanIzin 
        WHERE JenisIzin = @jenis 
        AND Status = 'Approved'
        AND TanggalAkhir >= CAST(GETDATE() AS DATE)";

            var parameters = new Dictionary<string, object>
            {
        { "@jenis", jenisIzin }
    };

            object result = ExecuteScalar(query, parameters);
            return result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }
        public object ExecuteScalar(string query, Dictionary<string, object> parameters)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value);
                    }

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }

        }
        public DataTable GetLaporanAbsensi()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = @"
            SELECT A.IdKaryawan, A.Tanggal, A.JamKeluar, K.Nama
            FROM Absensi A
            INNER JOIN Karyawan K ON A.IdKaryawan = K.Id
            ORDER BY A.Tanggal DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        public void RefreshAbsensiNamaKaryawan()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = @"
            INSERT INTO AbsensiNamaKaryawan (Id, NamaKaryawan, Tanggal, JamMasuk, JamKeluar)
            SELECT 
                A.Id,
                K.Nama,
                A.Tanggal,
                A.JamMasuk,
                A.JamKeluar
            FROM Absensi A
            JOIN Karyawan K ON A.IdKaryawan = K.Id
            WHERE NOT EXISTS (
                SELECT 1 FROM AbsensiNamaKaryawan ANK WHERE ANK.Id = A.Id
            );";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }




    }

}