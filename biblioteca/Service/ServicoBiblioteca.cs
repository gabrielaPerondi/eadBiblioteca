using System;
using System.Collections.Generic;
using biblioteca.Models;
using biblioteca.Repositorios; //usei para referenciar as class de repositorio 
namespace biblioteca.Service
{
    public class ServicoBiblioteca
    {
        UsuarioRepository usuarioRepo = new UsuarioRepository();
        private AutorRepository autorRepo = new AutorRepository();
        private LivroRepository livroRepo = new LivroRepository();
        private EmprestimoRepository emprestimoRepo = new EmprestimoRepository();

        //Usuário
        public int CadastrarUsuario(string nome)
        {
            var usuario = new Usuario { Nome = nome };
            return usuarioRepo.Adicionar(usuario);
        }

        public List<Usuario> ListarUsuarios()
        {
            return usuarioRepo.Listar();
        }

        // autor
        public int CadastrarAutor(string nome)
        {
            var a = new Autor { Nome = nome };
            return autorRepo.Adicionar(a);
        }

        public List<Autor> ListarAutores()
        {
            return autorRepo.Listar();
        }

        // Livro
        public int CadastrarLivro(string titulo, int idAutor)
        {
            var l = new Livro { Titulo = titulo, IdAutor = idAutor, Disponivel = true };
            return livroRepo.Adicionar(l);
        }

        public List<Livro> ListarLivros()
        {
            return livroRepo.Listar();
        }

        public Livro BuscarLivro(int id)
        {
            return livroRepo.BuscarPorId(id);
        }

        // Emprestimos 
        public string RegistrarEmprestimo(int idUsuario, int idLivro)
        {
            var livro = livroRepo.BuscarPorId(idLivro);
            if (livro == null) return "Livro não encontrado.";
            if (!livro.Disponivel) return "Livro indisponível.";

            var e = new Emprestimo
            {
                IdUsuario = idUsuario,
                IdLivro = idLivro,
                DataEmprestimo = DateOnly.FromDateTime(DateTime.Now),
            };

            emprestimoRepo.Adicionar(e);
            livroRepo.AtualizarDisponivel(idLivro, false);

            return "Empréstimo registrado!";
        }

        public string RegistrarDevolucao(int idEmprestimo)
        {
            var e = emprestimoRepo.BuscarPorId(idEmprestimo);
            if (e == null) return "Empréstimo não encontrado.";
            if (e.DataDevolucao != null) return "Livro já devolvido.";

            emprestimoRepo.RegistrarDevolucao(idEmprestimo, DateOnly.FromDateTime(DateTime.Now));
            livroRepo.AtualizarDisponivel(e.IdLivro, true);

            return "Devolução registrada!";
        }

        public List<Emprestimo> HistoricoUsuario(int idUsuario)
        {
            return emprestimoRepo.ListarPorUsuario(idUsuario);
        }
    }
}