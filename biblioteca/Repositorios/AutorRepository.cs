using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using biblioteca.Models;

namespace biblioteca.Repositorios
{
    public class AutorRepository
    {
        public int Adicionar(Autor autor)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("INSERT INTO Autor (Nome) OUTPUT INSERTED.Id VALUES (@Nome);", (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Nome", autor.Nome);

            conexao.Open();// abre a comunicaçao com o banco de dados
            int id = (int)comando.ExecuteScalar();//usado quando a consulta retorna um id e converte em int
            autor.Id = id; //o id retornado volta para o objeto autor
            conexao.Close();// e é essencial fechar a conexao para liberar recurso
            return id;
        }

        public static Autor BuscarPorId(int id)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("SELECT Id, Nome FROM Autor WHERE Id=@Id;", (SqlConnection)conexao);// busca o id e nome para o id expecifico que foi inserido
            comando.Parameters.AddWithValue("@Id", id);

            conexao.Open();
            var leitor = comando.ExecuteReader();// é como um leitor de linha
            Autor autor = null;
            if (leitor.Read())//se o autor foi encontrado
            {
                autor = new Autor();// uma nova instancia é criada
                autor.Id = (int)leitor["Id"];//o id é lido e converte em int
                autor.Nome = (string)leitor["Nome"];
            }

            conexao.Close();
            return autor;
        }

        public List<Autor> Listar()
        {
            var lista = new List<Autor>();// cria list fazia
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("SELECT Id, Nome FROM Autor ORDER BY Nome;", (SqlConnection)conexao);

            conexao.Open();
            var leitor = comando.ExecuteReader();

            while (leitor.Read())// usa um loop
            {
                var autor = new Autor();
                autor.Id = (int)leitor["Id"];
                autor.Nome = (string)leitor["Nome"];
                lista.Add(autor);
            }

            conexao.Close();
            return lista;
        }

    }
}