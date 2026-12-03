using Dapper;
using Microsoft.Data.Sqlite;
using PruebaMoviles.Models;
using System;
using System.Collections.Generic;

namespace PruebaMoviles.Data
{
    public class Libros
    {
        private SqliteConnection SqliteConnection;

        public Libros(string nombreBdd)
        {
            string rutaBdd = System.IO.Path
                                .Combine(Environment.GetFolderPath(
                                            Environment.SpecialFolder.LocalApplicationData),
                                            nombreBdd
                                );

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Libros (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Titulo TEXT NOT NULL,
                            Editorial TEXT NOT NULL,
                            AnioPublicacion INTEGER NOT NULL,
                            Paginas INTEGER NOT NULL,
                            Precio REAL NOT NULL,
                            Autor TEXT NOT NULL
                        );";
            SqliteConnection.Execute(sql);
        }

        public Libro Insertar(Libro libro)
        {
            string sql = @"INSERT INTO Libros (Titulo, Editorial, AnioPublicacion, Paginas, Precio, Autor) 
                           VALUES (@Titulo, @Editorial, @AnioPublicacion, @Paginas, @Precio, @Autor);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, libro);
            libro.Id = nuevoId;
            return libro;
        }

        public List<Libro> Leer()
        {
            string sql = @"SELECT * FROM Libros;";
            return SqliteConnection.Query<Libro>(sql).AsList();
        }

        public Libro? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Libros WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Libro>(sql, new { Id = id });
        }

        public List<Libro> LeerPorAutor(string autor)
        {
            string sql = @"SELECT * FROM Libros WHERE Autor LIKE @Autor;";
            return SqliteConnection.Query<Libro>(sql, new { Autor = $"%{autor}%" }).AsList();
        }

        public bool Actualizar(Libro libro)
        {
            string sql = @"UPDATE Libros 
                           SET Titulo = @Titulo, 
                               Editorial = @Editorial, 
                               AnioPublicacion = @AnioPublicacion, 
                               Paginas = @Paginas, 
                               Precio = @Precio,
                               Autor = @Autor
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, libro) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Libros WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
