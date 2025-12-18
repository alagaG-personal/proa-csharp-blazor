using System.ComponentModel.DataAnnotations;

namespace PharmaSystem2.Entities
{
    public class Funcionario
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        public string CPF { get; set; } = string.Empty;

        public string Cargo { get; set; } = "Atendente";
    }
}