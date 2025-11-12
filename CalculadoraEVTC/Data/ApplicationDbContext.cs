using CalculadoraEVTC.Models;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraEVTC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cotacao> Cotacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cotacao>(entity =>
        {
            entity.ToTable("Cotacao");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Data)
                .IsRequired()
                .HasConversion(
                    v => v.ToString("yyyy-MM-dd"),
                    v => DateTime.Parse(v));
            entity.Property(e => e.Indexador).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Valor).HasColumnType("REAL").IsRequired();
        });
    }
}

