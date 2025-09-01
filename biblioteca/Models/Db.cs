using System;
using System.Data;
using System.Data.SqlClient;

namespace biblioteca.Models
{
    public class Db
    {
        // definiçao da string de conexao do SQLserver
        public static string ConnectionString { get; set; } = "Server=localhost\\SQLEXPRESS;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static IDbConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
       //esses dois seguintes ajudam a transformar o Dateonly do c# em Datetime do DB
        public static DateTime ToDateTime(DateOnly d) => d.ToDateTime(TimeOnly.MinValue);
        public static DateOnly ToDateOnly(DateTime dt) => DateOnly.FromDateTime(dt);
    }
}