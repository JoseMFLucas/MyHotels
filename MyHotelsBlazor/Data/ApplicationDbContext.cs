using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
// O namespace onde estão as entidades do MyHotels.
using MyHotelsBlazor.Entities;

namespace MyHotelsBlazor.Data
{
    // O contexto representa a base de dados no código C#.
    // Herda de IdentityDbContext, por isso já traz as tabelas dos utilizadores e dos roles.
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        // Cada DbSet dá origem a uma tabela, com o nome da propriedade.
        public DbSet<Pais> Paises { get; set; }
        public DbSet<Cidade> Cidades { get; set; }
        public DbSet<Morada> Moradas { get; set; }
        public DbSet<UtilizadorMorada> UtilizadoresMoradas { get; set; }
        public DbSet<Estabelecimento> Estabelecimentos { get; set; }
        public DbSet<Caracteristica> Caracteristicas { get; set; }
        public DbSet<EstabelecimentoCaracteristica> EstabelecimentosCaracteristicas { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Alojamento> Alojamentos { get; set; }
        public DbSet<AlojamentoCaracteristica> AlojamentosCaracteristicas { get; set; }
        public DbSet<Disponibilidade> Disponibilidades { get; set; }
        public DbSet<Imagem> Imagens { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<ReservaAlojamento> ReservasAlojamentos { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }
        public DbSet<Fatura> Faturas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Tem de ficar em primeiro lugar: configura as tabelas do Identity.
            base.OnModelCreating(builder);

            // Por omissão, apagar o "pai" apaga os "filhos" (Cascade). Nestes casos
            // não queremos isso, e o SQL Server também não aceita vários caminhos de
            // cascata até à mesma tabela. Restrict = não deixa apagar enquanto houver filhos.

            // Não se apaga uma morada que esteja a ser usada por um estabelecimento.
            builder.Entity<Estabelecimento>()
                .HasOne(e => e.morada).WithMany(m => m.estabelecimentos)
                .HasForeignKey(e => e.MoradaId).OnDelete(DeleteBehavior.Restrict);

            // Não se apaga uma categoria que ainda tenha alojamentos.
            builder.Entity<Alojamento>()
                .HasOne(a => a.categoria).WithMany(c => c.alojamentos)
                .HasForeignKey(a => a.CategoriaId).OnDelete(DeleteBehavior.Restrict);

            // Subcategorias: não se apaga uma categoria que tenha subcategorias.
            builder.Entity<Categoria>()
                .HasOne(c => c.categoriaPai).WithMany(c => c.subcategorias)
                .HasForeignKey(c => c.CategoriaPaiId).OnDelete(DeleteBehavior.Restrict);

            // Regra do enunciado: um alojamento só se apaga se não tiver reservas.
            builder.Entity<ReservaAlojamento>()
                .HasOne(r => r.alojamento).WithMany(a => a.reservas)
                .HasForeignKey(r => r.AlojamentoId).OnDelete(DeleteBehavior.Restrict);

            // Não se apaga um utilizador que tenha reservas (ficam no histórico).
            builder.Entity<Reserva>()
                .HasOne(r => r.utilizador).WithMany(u => u.reservas)
                .HasForeignKey(r => r.UtilizadorId).OnDelete(DeleteBehavior.Restrict);

            // Relação 1:1 entre Pagamento e Fatura.
            builder.Entity<Fatura>()
                .HasOne(f => f.pagamento).WithOne(p => p.fatura)
                .HasForeignKey<Fatura>(f => f.PagamentoId);

            // O código da reserva é único.
            builder.Entity<Reserva>().HasIndex(r => r.Codigo).IsUnique();
        }
    }
}
