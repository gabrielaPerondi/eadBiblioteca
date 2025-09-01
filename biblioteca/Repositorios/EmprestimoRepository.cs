using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using biblioteca.Models;
namespace biblioteca.Repositorios
{
    public class EmprestimoRepository
    {
        public int Adicionar(Emprestimo emprestimo)
        {
            // garante data válida
            if (emprestimo.DataEmprestimo == default)
                emprestimo.DataEmprestimo = DateOnly.FromDateTime(DateTime.Now);

            var conexao = Db.GetConnection();
            var comando = new SqlCommand(
                "INSERT INTO Emprestimo (IdUsuario, IdLivro, DataEmprestimo, DataDevolucao) OUTPUT INSERTED.Id " +
                "VALUES (@IdUsuario, @IdLivro, @DataEmp, @DataDev);", (SqlConnection)conexao);

            comando.Parameters.AddWithValue("@IdUsuario", emprestimo.IdUsuario);
            comando.Parameters.AddWithValue("@IdLivro", emprestimo.IdLivro);
            comando.Parameters.AddWithValue("@DataEmp", Db.ToDateTime(emprestimo.DataEmprestimo));

            object valorDataDevolucao = (emprestimo.DataDevolucao != null)
                ? Db.ToDateTime(emprestimo.DataDevolucao)
                : DBNull.Value;
            comando.Parameters.AddWithValue("@DataDev", valorDataDevolucao);

            conexao.Open();
            int id = (int)comando.ExecuteScalar();
            emprestimo.Id = id;
            conexao.Close();

            return id;
        }

        public Emprestimo BuscarPorId(int id)
        {
            var conexao = Db.GetConnection();
            var comando = new SqlCommand("SELECT Id, IdUsuario, IdLivro, DataEmprestimo, DataDevolucao FROM Emprestimo WHERE Id=@Id;", (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Id", id);

            conexao.Open();
            var leitor = comando.ExecuteReader();

            Emprestimo emprestimo = null;
            if (leitor.Read())
            {
                emprestimo = new Emprestimo();
                emprestimo.Id = (int)leitor["Id"];
                emprestimo.IdUsuario = (int)leitor["IdUsuario"];
                emprestimo.IdLivro = (int)leitor["IdLivro"];
                emprestimo.DataEmprestimo = Db.ToDateOnly((DateTime)leitor["DataEmprestimo"]);

                if (leitor["DataDevolucao"] != DBNull.Value)
                {
                    emprestimo.DataDevolucao = Db.ToDateOnly((DateTime)leitor["DataDevolucao"]);
                }
            }

            conexao.Close();
            return emprestimo;
        }

        public List<Emprestimo> ListarPorUsuario(int idUsuario)
        {
            var lista = new List<Emprestimo>();
            var conexao = Db.GetConnection();
            var comando = new SqlCommand(
                "SELECT Id, IdUsuario, IdLivro, DataEmprestimo, DataDevolucao FROM Emprestimo WHERE IdUsuario=@IdUsuario ORDER BY DataEmprestimo DESC;",
                (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@IdUsuario", idUsuario);

            conexao.Open();
            var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                var emprestimo = new Emprestimo();
                emprestimo.Id = (int)leitor["Id"];
                emprestimo.IdUsuario = (int)leitor["IdUsuario"];
                emprestimo.IdLivro = (int)leitor["IdLivro"];
                emprestimo.DataEmprestimo = Db.ToDateOnly((DateTime)leitor["DataEmprestimo"]);

                if (leitor["DataDevolucao"] != DBNull.Value)
                {
                    emprestimo.DataDevolucao = Db.ToDateOnly((DateTime)leitor["DataDevolucao"]);
                }

                lista.Add(emprestimo);
            }

            conexao.Close();
            return lista;
        }

        public void RegistrarDevolucao(int idEmprestimo, DateOnly dataDevolucao)
        {
            var conexao = Db.GetConnection();//conexao ativa com odb e a class db é resposavel por gerenciar a confiuracao da conexao
            var comando = new SqlCommand("UPDATE Emprestimo SET DataDevolucao=@Dev WHERE Id=@Id;", (SqlConnection)conexao);
            comando.Parameters.AddWithValue("@Dev", Db.ToDateTime(dataDevolucao));
            comando.Parameters.AddWithValue("@Id", idEmprestimo);

            conexao.Open();
            comando.ExecuteNonQuery();
            conexao.Close();
        }

    }
}