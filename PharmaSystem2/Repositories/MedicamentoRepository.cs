using Microsoft.EntityFrameworkCore;
using PharmaSystem2.Data;
using PharmaSystem2.Entities;

namespace PharmaSystem2.Repositories
{
    public class MedicamentoRepository : IMedicamentoRepository
    {
        private readonly ApplicationDbContext _context;

        // Injeção de dependência do Contexto APENAS aqui
        public MedicamentoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Medicamento>> ObterTodosAsync()
        {
            // AsNoTracking(): Vital para performance em listagens (leitura apenas).
            // Evita que o EF Core fique monitorando alterações nesses objetos.
            return await _context.Medicamentos.AsNoTracking().ToListAsync();
        }

        public async Task<Medicamento?> ObterPorIdAsync(int id)
        {
            return await _context.Medicamentos.FindAsync(id);
        }

        public async Task AdicionarAsync(Medicamento medicamento)
        {
            _context.Medicamentos.Add(medicamento);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Medicamento medicamento)
        {
            _context.Medicamentos.Update(medicamento);
            await _context.SaveChangesAsync();
        }

        public async Task DeletarAsync(int id)
        {
            var medicamento = await _context.Medicamentos.FindAsync(id);
            if (medicamento != null)
            {
                _context.Medicamentos.Remove(medicamento);
                await _context.SaveChangesAsync();
            }
        }
    }
}
