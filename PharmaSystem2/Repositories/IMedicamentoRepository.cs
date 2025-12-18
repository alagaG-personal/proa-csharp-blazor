using Microsoft.EntityFrameworkCore;
using PharmaSystem2.Entities;

namespace PharmaSystem2.Repositories
{
    public interface IMedicamentoRepository
    {
        // Retorna uma lista de medicamentos
        Task<List<Medicamento>> ObterTodosAsync();

        // Busca um único medicamento pelo ID
        Task<Medicamento?> ObterPorIdAsync(int id);

        // Adiciona um novo registro
        Task AdicionarAsync(Medicamento medicamento);

        // Atualiza um registro existente
        Task AtualizarAsync(Medicamento medicamento);

        // Remove um registro pelo ID
        Task DeletarAsync(int id);
    }
}
