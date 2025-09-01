using System.Data.SqlClient;

namespace biblioteca.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public override string ToString() => $"Usuário {Id} - {Nome}";
    }
}