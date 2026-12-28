using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Data
{
    /// <summary>
    /// Contexto da API. É o MESMO modelo de dados da Gestão de Alojamentos,
    /// apontado à MESMA base de dados (MyHotelsDB).
    ///
    /// ATENÇÃO: a API NÃO cria migrations. O esquema pertence à Gestão de
    /// Alojamentos; se as duas aplicações criassem migrations, a tabela
    /// __EFMigrationsHistory ficava com dois históricos misturados.
    /// Se o modelo mudar, muda-se na Gestão de Alojamentos e copia-se a
    /// classe alterada para aqui (ficha 6, secção 0.4).
    /// </summary>
    public class AppDbContext(DbContextOptions<AppDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<TipoAlojamento> TiposAlojamento { get; set; }
        public DbSet<ModoDisponibilizacao> ModosDisponibilizacao { get; set; }
        public DbSet<Alojamento> Alojamentos { get; set; }
        public DbSet<Morada> Moradas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<ItemReserva> ItensReserva { get; set; }
        public DbSet<Recibo> Recibos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Categoria>().HasIndex(c => c.Nome).IsUnique();
            builder.Entity<TipoAlojamento>().HasIndex(t => t.Nome).IsUnique();
            builder.Entity<ModoDisponibilizacao>().HasIndex(m => m.Nome).IsUnique();
            builder.Entity<Reserva>().HasIndex(r => r.Referencia).IsUnique();
            builder.Entity<Recibo>().HasIndex(r => r.NumeroRecibo).IsUnique();

            builder.Entity<Alojamento>()
                .HasOne(a => a.Categoria).WithMany(c => c.Alojamentos)
                .HasForeignKey(a => a.CategoriaId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alojamento>()
                .HasOne(a => a.TipoAlojamento).WithMany(t => t.Alojamentos)
                .HasForeignKey(a => a.TipoAlojamentoId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alojamento>()
                .HasOne(a => a.ModoDisponibilizacao).WithMany(m => m.Alojamentos)
                .HasForeignKey(a => a.ModoDisponibilizacaoId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alojamento>()
                .HasOne(a => a.Morada).WithOne(m => m.Alojamento)
                .HasForeignKey<Alojamento>(a => a.MoradaId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alojamento>().HasIndex(a => a.MoradaId).IsUnique();

            builder.Entity<Reserva>()
                .HasOne(r => r.Cliente).WithMany(u => u.Reservas)
                .HasForeignKey(r => r.ClienteId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Morada).WithMany()
                .HasForeignKey(u => u.MoradaId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ItemReserva>()
                .HasOne(i => i.Reserva).WithMany(r => r.Itens)
                .HasForeignKey(i => i.ReservaId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ItemReserva>()
                .HasOne(i => i.Alojamento).WithMany(a => a.ItensReserva)
                .HasForeignKey(i => i.AlojamentoId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ItemReserva>()
                .HasIndex(i => new { i.ReservaId, i.AlojamentoId }).IsUnique();

            builder.Entity<Categoria>()
                .Property(c => c.Ativo).HasDefaultValue(true).HasSentinel(true);

            builder.Entity<Recibo>()
                .HasOne(r => r.Reserva).WithOne(v => v.Recibo)
                .HasForeignKey<Recibo>(r => r.ReservaId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Recibo>().HasIndex(r => r.ReservaId).IsUnique();
        }
    }
}
