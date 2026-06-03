using Microsoft.Data.SqlClient;
using BibliotecaApp.Data;

namespace BibliotecaApp.Models
{
    public class Usuario
    {
        public string Nombre { get; set; } = "";
        public string Password { get; set; } = "";

        public static bool Autenticar(string nombre, string password)
        {
            const string sql = "SELECT COUNT(*) FROM usuarios WHERE nombre = @nom AND password = @pass";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nom", nombre);
            cmd.Parameters.AddWithValue("@pass", password);
            int count = (int)cmd.ExecuteScalar()!;
            return count > 0;
        }
    }
}