using Microsoft.EntityFrameworkCore;

namespace SWE2_Prova2_API.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Produto> Produtos { get; set; }
    }
}
