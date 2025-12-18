using System.ComponentModel.DataAnnotations;

namespace PharmaSystem2.Entities
{
    public class Medicamento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Laboratorio { get; set; } = string.Empty;

        [Range(0.01, 10000, ErrorMessage = "Preço inválido")]
        public decimal Preco { get; set; }

        public int Estoque { get; set; }
    }
}