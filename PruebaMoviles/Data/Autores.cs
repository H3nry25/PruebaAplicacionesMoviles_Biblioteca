using Dapper;
using Microsoft.Data.Sqlite;
using PruebaMoviles.Models;
using System;
using System.Collections.Generic;

namespace PruebaMoviles.Data
{
    public class Autores
    {
        private SqliteConnection SqliteConnection;

        public Autores(string nombreBdd)
        {
            string rutaBdd = System.IO.Path
                                .Combine(Environment.GetFolderPath(
                                            Environment.SpecialFolder.LocalApplicationData),
                                            nombreBdd
                                );

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Autores (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Nacionalidad TEXT
                        );";
            SqliteConnection.Execute(sql);
        }

        public Autor Insertar(Autor autor)
        {
            string sql = @"INSERT INTO Autores (Nombre, Nacionalidad) 
                           VALUES (@Nombre, @Nacionalidad);
                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, autor);
            autor.Id = nuevoId;
            return autor;
        }

        public List<Autor> Leer()
        {
            string sql = @"SELECT * FROM Autores;";
            return SqliteConnection.Query<Autor>(sql).AsList();
        }

        public Autor? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Autores WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Autor>(sql, new { Id = id });
        }

        public List<Autor> LeerPorNombre(string nombre)
        {
            string sql = @"SELECT * FROM Autores WHERE Nombre LIKE @Nombre;";
            return SqliteConnection.Query<Autor>(sql, new { Nombre = $"%{nombre}%" }).AsList();
        }

        public bool Actualizar(Autor autor)
        {
            string sql = @"UPDATE Autores 
                           SET Nombre = @Nombre, 
                               Nacionalidad = @Nacionalidad
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, autor) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Autores WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
