using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using biblioteca.Models;
namespace biblioteca.Repositorios
{
    public class LivroRepository
    {
         public int Adicionar(Livro livro)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand(
                "INSERT INTO Livro (Titulo, IdAutor, Disponivel) OUTPUT INSERTED.Id VALUES (@Titulo, @IdAutor, @Disponivel);",
                (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Titulo", livro.Titulo);
            comando.Parameters.AddWithValue("@IdAutor", livro.IdAutor);
            comando.Parameters.AddWithValue("@Disponivel", livro.Disponivel);

            conexao.Open();
            int id = (int)comando.ExecuteScalar();
            livro.Id = id;
            conexao.Close();

            return id;
        }

        public Livro BuscarPorId(int id)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("SELECT Id, Titulo, IdAutor, Disponivel FROM Livro WHERE Id=@Id;", (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Id", id);

            conexao.Open();
            var leitor = comando.ExecuteReader();

            Livro livro = null;
            if (leitor.Read())
            {
                livro = new Livro();
                livro.Id = (int)leitor["Id"];
                livro.Titulo = (string)leitor["Titulo"];
                livro.IdAutor = (int)leitor["IdAutor"];
                livro.Disponivel = (bool)leitor["Disponivel"];
            }

            conexao.Close();
            return livro;
        }

        public List<Livro> Listar()
        {
            var lista = new List<Livro>();
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("SELECT Id, Titulo, IdAutor, Disponivel FROM Livro ORDER BY Titulo;", (SqlConnection)conexao);

            conexao.Open();
            var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                var l = new Livro();
                l.Id = (int)leitor["Id"];
                l.Titulo = (string)leitor["Titulo"];
                l.IdAutor = (int)leitor["IdAutor"];
                l.Disponivel = (bool)leitor["Disponivel"];
                lista.Add(l);
            }

            conexao.Close();
            return lista;
        }

        public void AtualizarDisponivel(int idLivro, bool disponivel)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("UPDATE Livro SET Disponivel=@Disp WHERE Id=@Id;", (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Disp", disponivel);
            comando.Parameters.AddWithValue("@Id", idLivro);

            conexao.Open();
            comando.ExecuteNonQuery();
            conexao.Close();
        }

    }
}