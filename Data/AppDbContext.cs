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
            // Configura relação N:1 entre Usuario e TipoUsuario
            // Muitos usuários podem ter o mesmo TipoUsuario
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.TipoUsuario)
                .WithMany()
                .HasForeignKey(u => u.IdTipoUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);

            // Configuração da relação 1:N entre Usuario e Pedido
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Usuario)          // Um pedido tem um usuário
                .WithMany(u => u.Pedidos)        // Um usuário tem muitos pedidos
                .HasForeignKey(p => p.IdUsuario) // Chave estrangeira
                .OnDelete(DeleteBehavior.Restrict); // Ou Cascade, SetNull, etc.

            // Configuração opcional para garantir que a FK seja obrigatória
            modelBuilder.Entity<Pedido>()
                .Property(p => p.IdUsuario)
                .IsRequired();

            base.OnModelCreating(modelBuilder);
        }
    }
}