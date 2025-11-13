using Microsoft.EntityFrameworkCore;
using Sistema_Restaurante.Models;

namespace Sistema_Restaurante.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TipoUsuario> TipoUsuarios { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configura relação 1:1 entre Usuario e TipoUsuario
            // Usuario.IdTipoUsuario é FK para TipoUsuario.Id
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.TipoUsuario)
                .WithOne()
                .HasForeignKey<Usuario>(u => u.IdTipoUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}