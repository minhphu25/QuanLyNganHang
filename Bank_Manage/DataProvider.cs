using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace Bank_Manage
{
    internal class DataProvider
    {
        private string strcon = @"Data Source=localhost;Initial Catalog=banking;Integrated Security=True;TrustServerCertificate=True";
        public DataTable excQuery(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(strcon))
                {
                    sqlcon.Open();
                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    SqlDataAdapter da = new SqlDataAdapter(cmd); 
                    da.Fill(dt); 
                    sqlcon.Close(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến cơ sở dữ liệu:" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }
        public int excNonQuery(string query)
        {
            int dt = 0;
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(strcon))
                {
                    sqlcon.Open(); // Mở kết nối
                    SqlCommand cmd = new SqlCommand(query, sqlcon); // Tạo SqlCommand để thực thi câu lệnh
                    dt = cmd.ExecuteNonQuery();
                    sqlcon.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến cơ sở dữ liệu:" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }
        public object excScalar(string query)
        {
            object dt = 0;
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(strcon))
                {
                    sqlcon.Open();
                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    dt = cmd.ExecuteScalar();
                    sqlcon.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến cơ sở dữ liệu:" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public SqlConnection GetConnection()
        {
            SqlConnection sqlcon = new SqlConnection(strcon);
            try
            {
                sqlcon.Open();
                return sqlcon;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở kết nối đến cơ sở dữ liệu:" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public DataTable excQuery(string query, SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection sqlcon = new SqlConnection(strcon))
                {
                    sqlcon.Open();
                    SqlCommand cmd = new SqlCommand(query, sqlcon);
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi truy vấn có tham số:" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }
        public int excNonQuery(string query, SqlParameter[] parameters, SqlConnection sqlcon = null, SqlTransaction transaction = null)
        {
            int rowsAffected = 0;
            SqlConnection connectionToUse = sqlcon;
            bool disposeConnection = false; 

            if (connectionToUse == null) 
            {
                connectionToUse = new SqlConnection(strcon);
                connectionToUse.Open();
                disposeConnection = true;
            }
            try
            {
                SqlCommand cmd = new SqlCommand(query, connectionToUse, transaction);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi NonQuery có tham số:" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);              
                throw;
            }
            finally
            {         
                if (disposeConnection && connectionToUse.State == ConnectionState.Open)
                {
                    connectionToUse.Close();
                    connectionToUse.Dispose();
                }
            }
            return rowsAffected;
        }

       
        public object excScalar(string query, SqlParameter[] parameters, SqlConnection sqlcon = null, SqlTransaction transaction = null)
        {
            object result = null;
            SqlConnection connectionToUse = sqlcon;
            bool disposeConnection = false;

            if (connectionToUse == null) 
            {
                connectionToUse = new SqlConnection(strcon);
                connectionToUse.Open();
                disposeConnection = true;
            }

            try
            {
                SqlCommand cmd = new SqlCommand(query, connectionToUse, transaction);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                result = cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi Scalar có tham số:" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
              
                throw;
            }
            finally
            {
                if (disposeConnection && connectionToUse.State == ConnectionState.Open)
                {
                    connectionToUse.Close();
                    connectionToUse.Dispose();
                }
            }
            return result;
        }
    }
}