using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace MedicalAppointmentSystem
{
    public static class Db
    {
        public static string ConnectionString =>
        ConfigurationManager.ConnectionStrings["MedicalDb"].ConnectionString;


        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }


        // Read with DataReader → load into DataTable for binding
        public static DataTable ReadTable(string sql, Action<SqlCommand> parameterize = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                parameterize?.Invoke(cmd);
                var table = new DataTable();
                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { conn.Close(); }
                return table;
            }
        }


        public static object Scalar(string sql, Action<SqlCommand> parameterize)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                parameterize?.Invoke(cmd);
                try
                {
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                finally { conn.Close(); }
            }
        }


        public static int Execute(string sql, Action<SqlCommand> parameterize)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                parameterize?.Invoke(cmd);
                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 0;
                }
                finally { conn.Close(); }
            }
        }
    }
}