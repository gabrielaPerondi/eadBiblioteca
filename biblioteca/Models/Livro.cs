using System.Data.SqlClient;

namespace biblioteca.Models
{
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int IdAutor { get; set; }
        public bool Disponivel { get; set; } = true;
    }
}