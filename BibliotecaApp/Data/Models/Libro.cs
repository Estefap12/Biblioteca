using Microsoft.Data.SqlClient;
using BibliotecaApp.Data;

namespace BibliotecaApp.Models
{
    public class Libro
    {
        public int Codigo { get; set; }
        public string Titulo { get; set; } = "";
        public string Autor { get; set; } = "";

        public static List<Libro> ObtenerTodos()
        {
            var lista = new List<Libro>();
            const string sql = "SELECT codigo, titulo, autor FROM libros ORDER BY codigo";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(new Libro
                {
                    Codigo = reader.GetInt32(0),
                    Titulo = reader.GetString(1),
                    Autor = reader.GetString(2)
                });
            return lista;
        }

        public static Libro? ObtenerPorCodigo(int codigo)
        {
            const string sql = "SELECT codigo, titulo, autor FROM libros WHERE codigo = @cod";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@cod", codigo);
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return new Libro { Codigo = r.GetInt32(0), Titulo = r.GetString(1), Autor = r.GetString(2) };
            return null;
        }

        public static void Insertar(Libro l)
        {
            const string sql = "INSERT INTO libros(codigo,titulo,autor) VALUES(@c,@t,@a)";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@c", l.Codigo);
            cmd.Parameters.AddWithValue("@t", l.Titulo);
            cmd.Parameters.AddWithValue("@a", l.Autor);
            cmd.ExecuteNonQuery();
        }

        public static void Actualizar(Libro l)
        {
            const string sql = "UPDATE libros SET titulo=@t, autor=@a WHERE codigo=@c";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@t", l.Titulo);
            cmd.Parameters.AddWithValue("@a", l.Autor);
            cmd.Parameters.AddWithValue("@c", l.Codigo);
            cmd.ExecuteNonQuery();
        }

        public static void Eliminar(int codigo)
        {
            const string sql = "DELETE FROM libros WHERE codigo=@c";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@c", codigo);
            cmd.ExecuteNonQuery();
        }

        public static bool ExistePrestamo(int codigo)
        {
            const string sql = "SELECT COUNT(*) FROM prestamos WHERE codigolibro=@c";
            using var con = DatabaseHelper.GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@c", codigo);
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}