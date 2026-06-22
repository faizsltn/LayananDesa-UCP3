using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace ProjectUCP1_LayananDesa
{
    public class DAL
    {
        // Fungsi untuk mengambil IP Address secara otomatis
        public static string GetLocalIPAddress()
        {
            string localIP = string.Empty;
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        localIP = ip.ToString();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting local IP address: " + ex.Message);
            }
            return localIP;
        }

        // String koneksi yang menggunakan IP dinamis
        public static string GetConnectionString()
        {
            // Pastikan Initial Catalog sesuai dengan nama database kamu
            return $"Data Source={GetLocalIPAddress()};Initial Catalog=DBLayananDesa;User ID=sa;Password=PasswordSA;";
        }

        // 1. Method untuk mengambil data surat
        public DataTable GetSuratMasuk()
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand("sp_GetSuratMasuk", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        }

        // 2. Method untuk Update Status
        public void UpdateStatusSurat(int idSurat, string status, string idAdmin)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_UpdateStatusSurat", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPengajuan", idSurat);
                cmd.Parameters.AddWithValue("@StatusSurat", status);
                cmd.Parameters.AddWithValue("@IdAdmin", idAdmin);
                cmd.ExecuteNonQuery();
            }
        }

        // 3. Method untuk Hapus Data
        public void DeleteSurat(int idSurat)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_DeleteSurat", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPengajuan", idSurat);
                cmd.ExecuteNonQuery();
            }
        }

        // 4. Method untuk Insert Data
        public void InsertSurat(string nik, string jenis, string desk)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_InsertSurat", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NIK", nik);
                cmd.Parameters.AddWithValue("@JenisSurat", jenis);
                cmd.Parameters.AddWithValue("@Deskripsi", desk);
                cmd.ExecuteNonQuery();
            }
        }

        // 5. Method Login Admin
        public DataTable LoginAdmin(string username, string password)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                string query = "SELECT id_admin, nama_admin FROM ADMIN WHERE username = @user AND password = @pass";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // 6. Method Login Warga
        public DataTable LoginWarga(string username, string password)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                string query = "SELECT nik, nama FROM WARGA WHERE nama = @user AND password = @pass";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
    }
}