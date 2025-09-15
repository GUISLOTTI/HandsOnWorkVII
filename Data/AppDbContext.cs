using HandsOnWorkVII.Models;
using Microsoft.EntityFrameworkCore;

namespace HandsOnWorkVII.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Imovel> Imoveis { get; set; }
        public DbSet<TipoImovel> TipoImoveis { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pagamento>()
                .Property(p => p.ValorPagamento)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }  
}