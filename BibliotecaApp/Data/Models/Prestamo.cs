using Microsoft.Data.SqlClient;
using BibliotecaApp.Data;

namespace BibliotecaApp.Models
{
    public class Prestamo
    {
        public string DocSuscriptor { get; set; } = "";
        public int CodigoLibro { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public string NombreSuscriptor { get; set; } = "";
        public string TituloLibro { get; set; } = "";

        public static List<Prestamo> ObtenerTodos()
        {
            var lista = new List<Prestamo>();
            const string sql = @"
                SELECT p.docsuscriptor, s.nombre, p.codigolibro, l.titulo,
                       p.fechaprestamo, p.fechadevolucion
                FROM prestamos p
                INNER JOIN suscriptores s ON s.documento = p.docsuscriptor
                INNER JOIN libros l ON l.codigo = p.codigolibro
                ORDER BY p.fechaprestamo DESC";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Prestamo
                {
                    DocSuscriptor = r.GetString(0),
                    NombreSuscriptor = r.IsDBNull(1) ? "" : r.GetString(1),
                    CodigoLibro = r.GetInt32(2),
                    TituloLibro = r.GetString(3),
                    FechaPrestamo = r.GetDateTime(4),
                    FechaDevolucion = r.IsDBNull(5) ? null : r.GetDateTime(5)
                });
            return lista;
        }

        public static List<Prestamo> ObtenerVigentes()
        {
            var lista = new List<Prestamo>();
            const string sql = @"
                SELECT DISTINCT s.nombre, p.codigolibro, l.titulo, p.fechaprestamo
                FROM prestamos p
                INNER JOIN suscriptores s ON s.documento = p.docsuscriptor
                INNER JOIN libros l ON l.codigo = p.codigolibro
                WHERE p.fechadevolucion IS NULL
                ORDER BY s.nombre";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Prestamo
                {
                    NombreSuscriptor = r.IsDBNull(0) ? "" : r.GetString(0),
                    CodigoLibro = r.GetInt32(1),
                    TituloLibro = r.GetString(2),
                    FechaPrestamo = r.GetDateTime(3)
                });
            return lista;
        }

        public static void Insertar(Prestamo p)
        {
            const string sql = @"
                INSERT INTO prestamos(docsuscriptor, codigolibro, fechaprestamo, fechadevolucion)
                VALUES(@ds, @cl, @fp, @fd)";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ds", p.DocSuscriptor);
            cmd.Parameters.AddWithValue("@cl", p.CodigoLibro);
            cmd.Parameters.AddWithValue("@fp", p.FechaPrestamo);
            cmd.Parameters.AddWithValue("@fd", (object?)p.FechaDevolucion ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public static void Actualizar(Prestamo p, int codigoOriginal, DateTime fechaOriginal)
        {
            const string sql = @"
                UPDATE prestamos
                SET docsuscriptor=@ds, fechadevolucion=@fd
                WHERE codigolibro=@cl AND fechaprestamo=@fp";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ds", p.DocSuscriptor);
            cmd.Parameters.AddWithValue("@fd", (object?)p.FechaDevolucion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cl", codigoOriginal);
            cmd.Parameters.AddWithValue("@fp", fechaOriginal);
            cmd.ExecuteNonQuery();
        }

        public static void Eliminar(int codigoLibro, DateTime fechaPrestamo)
        {
            const string sql = "DELETE FROM prestamos WHERE codigolibro=@cl AND fechaprestamo=@fp";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@cl", codigoLibro);
            cmd.Parameters.AddWithValue("@fp", fechaPrestamo);
            cmd.ExecuteNonQuery();
        }
    }
}