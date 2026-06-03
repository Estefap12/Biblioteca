using Microsoft.Data.SqlClient;
using BibliotecaApp.Data;

namespace BibliotecaApp.Models
{
    public class Suscriptor
    {
        public string Documento { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Direccion { get; set; } = "";

        public static List<Suscriptor> ObtenerTodos()
        {
            var lista = new List<Suscriptor>();
            const string sql = "SELECT documento, nombre, direccion FROM suscriptores ORDER BY nombre";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Suscriptor
                {
                    Documento = r.GetString(0),
                    Nombre = r.IsDBNull(1) ? "" : r.GetString(1),
                    Direccion = r.IsDBNull(2) ? "" : r.GetString(2)
                });
            return lista;
        }

        public static Suscriptor? ObtenerPorDocumento(string doc)
        {
            const string sql = "SELECT documento, nombre, direccion FROM suscriptores WHERE documento=@d";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@d", doc);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return new Suscriptor
                {
                    Documento = r.GetString(0),
                    Nombre = r.IsDBNull(1) ? "" : r.GetString(1),
                    Direccion = r.IsDBNull(2) ? "" : r.GetString(2)
                };
            return null;
        }

        public static void Insertar(Suscriptor s)
        {
            const string sql = "INSERT INTO suscriptores(documento,nombre,direccion) VALUES(@d,@n,@dir)";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@d", s.Documento);
            cmd.Parameters.AddWithValue("@n", (object?)s.Nombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dir", (object?)s.Direccion ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public static void Actualizar(Suscriptor s)
        {
            const string sql = "UPDATE suscriptores SET nombre=@n, direccion=@dir WHERE documento=@d";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@n", (object?)s.Nombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dir", (object?)s.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@d", s.Documento);
            cmd.ExecuteNonQuery();
        }

        public static void Eliminar(string documento)
        {
            const string sql = "DELETE FROM suscriptores WHERE documento=@d";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@d", documento);
            cmd.ExecuteNonQuery();
        }

        public static bool ExistePrestamo(string documento)
        {
            const string sql = "SELECT COUNT(*) FROM prestamos WHERE docsuscriptor=@d";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@d", documento);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}