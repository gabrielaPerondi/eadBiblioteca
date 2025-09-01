using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using biblioteca.Models;
namespace biblioteca.Repositorios
{
    public class UsuarioRepository
    {
        public int Adicionar(Usuario usuario)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("INSERT INTO Usuario (Nome) OUTPUT INSERTED.Id VALUES (@Nome);", (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Nome", usuario.Nome);

            conexao.Open();
            int id = (int)comando.ExecuteScalar();
            usuario.Id = id;
            conexao.Close();

            return id;
        }
        public Usuario BuscarPorId(int id)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("SELECT Id, Nome FROM Usuario WHERE Id=@Id;", (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Id", id);

            conexao.Open();
            var leitor = comando.ExecuteReader();

            Usuario usuario = null;
            if (leitor.Read())
            {
                usuario = new Usuario();
                usuario.Id = (int)leitor["Id"];
                usuario.Nome = (string)leitor["Nome"];
            }

            conexao.Close();
            return usuario;
        }

        public List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("SELECT Id, Nome FROM Usuario ORDER BY Nome;", (SqlConnection)conexao);

            conexao.Open();
            var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                var u = new Usuario();
                u.Id = (int)leitor["Id"];
                u.Nome = (string)leitor["Nome"];
                lista.Add(u);
            }

            conexao.Close();
            return lista;
        }
    }
}



