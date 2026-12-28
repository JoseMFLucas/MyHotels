using GestaoAlojamentos.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoAlojamentos.Data
{
    /// <summary>
    /// Contexto da base de dados da aplicação de Gestão de Alojamentos.
    /// É o IdentityDbContext, por isso traz já as tabelas do Identity
    /// (AspNetUsers, AspNetRoles, AspNetUserRoles, ...) e acrescenta-lhes
    /// as tabelas do domínio da cadeia de hotéis.
    /// </summary>
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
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

            // ---------- Índices únicos e restrições (extra da ficha 5) ----------

            builder.Entity<Categoria>()
                .HasIndex(c => c.Nome)
                .IsUnique();

            builder.Entity<TipoAlojamento>()
                .HasIndex(t => t.Nome)
                .IsUnique();

            builder.Entity<ModoDisponibilizacao>()
                .HasIndex(m => m.Nome)
                .IsUnique();

            builder.Entity<Reserva>()
                .HasIndex(r => r.Referencia)
                .IsUnique();

            builder.Entity<Recibo>()
                .HasIndex(r => r.NumeroRecibo)
                .IsUnique();

            // ---------- Relações ----------

            // Categoria 1 --- N Alojamentos (apagar uma categoria com alojamentos é recusado)
            builder.Entity<Alojamento>()
                .HasOne(a => a.Categoria)
                .WithMany(c => c.Alojamentos)
                .HasForeignKey(a => a.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alojamento>()
                .HasOne(a => a.TipoAlojamento)
                .WithMany(t => t.Alojamentos)
                .HasForeignKey(a => a.TipoAlojamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alojamento>()
                .HasOne(a => a.ModoDisponibilizacao)
                .WithMany(m => m.Alojamentos)
                .HasForeignKey(a => a.ModoDisponibilizacaoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Alojamento 1 --- 1 Morada (a FK fica no Alojamento e tem de ser única,
            // para a mesma morada não servir dois alojamentos)
            builder.Entity<Alojamento>()
                .HasOne(a => a.Morada)
                .WithOne(m => m.Alojamento)
                .HasForeignKey<Alojamento>(a => a.MoradaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Alojamento>()
                .HasIndex(a => a.MoradaId)
                .IsUnique();

            // ApplicationUser 1 --- N Reservas
            builder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany(u => u.Reservas)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cliente 1 --- 1 Morada de faturação (opcional)
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Morada)
                .WithMany()
                .HasForeignKey(u => u.MoradaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Reserva 1 --- N Itens --- 1 Alojamento
            // Apagar um alojamento que já foi reservado é recusado.
            builder.Entity<ItemReserva>()
                .HasOne(i => i.Reserva)
                .WithMany(r => r.Itens)
                .HasForeignKey(i => i.ReservaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ItemReserva>()
                .HasOne(i => i.Alojamento)
                .WithMany(a => a.ItensReserva)
                .HasForeignKey(i => i.AlojamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            // O mesmo alojamento só aparece numa linha de cada reserva.
            builder.Entity<ItemReserva>()
                .HasIndex(i => new { i.ReservaId, i.AlojamentoId })
                .IsUnique();

            // As categorias que já existiam na base de dados ficam ativas.
            // HasSentinel(true): sem isto, o EF trocava um "false" explícito pelo valor por omissão.
            builder.Entity<Categoria>()
                .Property(c => c.Ativo)
                .HasDefaultValue(true)
                .HasSentinel(true);

            // Reserva 1 --- 1 Recibo
            builder.Entity<Recibo>()
                .HasOne(r => r.Reserva)
                .WithOne(v => v.Recibo)
                .HasForeignKey<Recibo>(r => r.ReservaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Recibo>()
                .HasIndex(r => r.ReservaId)
                .IsUnique();
        }
    }
}
