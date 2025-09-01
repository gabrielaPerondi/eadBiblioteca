using System;
using biblioteca.Service;

ServicoBiblioteca service = new ServicoBiblioteca();
int opcao = -1;

while (opcao != 0)
{
    Console.WriteLine("\n--- MENU BIBLIOTECA ---");
    Console.WriteLine("1 - Cadastrar Usuário");
    Console.WriteLine("2 - Cadastrar Autor");
    Console.WriteLine("3 - Cadastrar Livro");
    Console.WriteLine("4 - Registrar Empréstimo");
    Console.WriteLine("5 - Registrar Devolução");
    Console.WriteLine("6 - Histórico de Empréstimos");
    Console.WriteLine("7 - Listar Livros");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");

    opcao = int.Parse(Console.ReadLine()); // simples, sem validação
    Console.WriteLine();

    switch (opcao)
    {
        case 1:
            Console.Write("Nome do usuário: ");
            service.CadastrarUsuario(Console.ReadLine());
            Console.WriteLine("Usuário cadastrado!");
            break;

        case 2:
            Console.Write("Nome do autor: ");
            service.CadastrarAutor(Console.ReadLine());
            Console.WriteLine("Autor cadastrado!");
            break;

        case 3:
            Console.Write("Título do livro: ");
            string titulo = Console.ReadLine();
            Console.Write("ID do autor: ");
            service.CadastrarLivro(titulo, int.Parse(Console.ReadLine()));
            Console.WriteLine("Livro cadastrado!");
            break;

        case 4:
            Console.Write("ID do usuário: ");
            int idUsuario = int.Parse(Console.ReadLine());
            Console.Write("ID do livro: ");
            Console.WriteLine(service.RegistrarEmprestimo(idUsuario, int.Parse(Console.ReadLine())));
            break;

        case 5:
            Console.Write("ID do empréstimo: ");
            Console.WriteLine(service.RegistrarDevolucao(int.Parse(Console.ReadLine())));
            break;

        case 6:
            Console.Write("ID do usuário: ");
            foreach (var e in service.HistoricoUsuario(int.Parse(Console.ReadLine())))
                Console.WriteLine($"ID: {e.Id}, Livro: {e.IdLivro}, Emprestado: {e.DataEmprestimo}, Devolução: {(e.DataDevolucao == DateOnly.MinValue ? "Não devolvido" : e.DataDevolucao.ToString())}");
            break;

        case 7:
            foreach (var l in service.ListarLivros())
                Console.WriteLine($"ID: {l.Id}, Título: {l.Titulo}, Autor: {l.IdAutor}, Disponível: {l.Disponivel}");
            break;

        case 0:
            Console.WriteLine("Saindo...");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}
