using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLbanhang
{
    public class DataProvider
    {
        public static string ChuoiKetNoi
        {
            get
            {
                return @"Data Source=LAPTOP-I6OT51T1;Initial Catalog=QLBanHang;Integrated Security=True;";
                //var connStr = ConfigurationManager.ConnectionStrings["MyConnStr"];
                //var myValue = ConfigurationManager.AppSettings["myKey"];
                return ConfigurationManager.ConnectionStrings["MyConnStr"].ToString();
            }
        }

        public static DataTable TruyVanLayDuLieu(string sql)
        {
            DataTable dt = new DataTable();
            var connection = new SqlConnection(ChuoiKetNoi);
            var dataAdapter = new SqlDataAdapter(sql, connection);
            dataAdapter.Fill(dt);   
            
            return dt;
        }

        public static DataTable QueryData(string sql, CommandType type, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            var connection = new SqlConnection(ChuoiKetNoi);
            var command = new SqlCommand();
            command.Connection = connection;
            command.CommandType = type;
            command.CommandText = sql;

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            var dataAdapter = new SqlDataAdapter(command); 
            dataAdapter.Fill(dt);
            return dt;
        }
        public static bool TruyVanXuLyDuLieu(string sql)
        {
            try
            {
                var connection = new SqlConnection(ChuoiKetNoi);
                var command = new SqlCommand(sql, connection);
                command.Connection.Open();
                command.ExecuteNonQuery();
                command.Connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool Execute(string sql, CommandType type, SqlParameter[] parameters)
        {
            try
            {
                using (var connection = new SqlConnection(ChuoiKetNoi))
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddRange(parameters);  // Thêm tham số vào câu lệnh SQL
                        connection.Open();
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception details
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public static bool TruyVanXuLyDuLieu(string sql, SqlParameter[] parameters)
        {
            try
            {
                using (var connection = new SqlConnection(ChuoiKetNoi))
                {
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddRange(parameters);  // Thêm các tham số vào câu lệnh SQL
                        connection.Open();
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi lại chi tiết lỗi
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public static void ExecuteWithException(string sql, CommandType type, SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(ChuoiKetNoi))
            using (var command = new SqlCommand(sql, connection))
            {
                command.CommandType = type;
                command.Parameters.AddRange(parameters);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public static object ExecuteScalar(string sql, SqlParameter[] parameters)
        {
            try
            {
                using (var connection = new SqlConnection(ChuoiKetNoi))
                using (var command = new SqlCommand(sql, connection))
                {
                    command.CommandType = CommandType.Text;
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    connection.Open();
                    return command.ExecuteScalar(); // Trả về giá trị MaThanhToan vừa tạo
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
