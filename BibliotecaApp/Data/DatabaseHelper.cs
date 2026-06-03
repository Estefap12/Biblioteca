using Microsoft.Data.SqlClient;

namespace BibliotecaApp.Data
{
    public static class DatabaseHelper

    {
        private static string _connectionString =
            @"Server=ESTEFA;Database=BibliotecaDB;Integrated Security=True;TrustServerCertificate=True;";

        public static string ConnectionString
        {
            get => _connectionString;
            set => _connectionString = value;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var con = GetConnection();
                con.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}