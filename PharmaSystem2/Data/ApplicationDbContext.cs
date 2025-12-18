using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PharmaSystem2.Entities;

namespace PharmaSystem2.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Medicamento> Medicamentos { get; set; }
        public DbSet<Funcionario> Funcionarios{ get; set; }
        public DbSet<Venda> Vendas { get; set; }
    }
}
