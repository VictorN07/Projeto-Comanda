using Microsoft.EntityFrameworkCore;

namespace Projeto_ComandaBiblioteca {
    public class DataContext: DbContext {
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Vendas> Vendas { get; set; }
        public DbSet<ItemVenda> ItemVendas { get; set; }
        public DbSet<PagamentosVenda> PagamentosVenda { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
            string pastaDoExecutavel = AppDomain.CurrentDomain.BaseDirectory;
            string caminhoCompleto = Path.Combine(pastaDoExecutavel, "comandaBanco.db");

            optionsBuilder.UseSqlite($"Data Source={caminhoCompleto}");
        }

    }
}
