using Microsoft.EntityFrameworkCore;
using faturamento_service.Models;

namespace faturamento_service.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<NotaFiscal> NotasFiscais { get; set; }
        public DbSet<NotaFiscalItem> NotasFiscaisItens { get; set; }
    }
}