namespace PharmaSystem2.Entities
{
    public class Venda
    {
        public int Id { get; set; }
        public DateTime DataVenda { get; set; } = DateTime.Now;
        public decimal ValorTotal { get; set; }
        public string NomeMedicamento { get; set; } = string.Empty; // Simplificação para o gráfico
    }
}