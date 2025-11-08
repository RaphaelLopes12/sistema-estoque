using EstoqueAPI.Features.Produtos;
using Microsoft.EntityFrameworkCore;

namespace EstoqueAPI.Common.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nome)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Descricao)
                .HasMaxLength(500);

            entity.Property(e => e.PrecoVenda)
                .HasPrecision(18, 2);

            entity.Property(e => e.PrecoCusto)
                .HasPrecision(18, 2);

            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}