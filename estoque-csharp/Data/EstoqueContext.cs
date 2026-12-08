using Microsoft.EntityFrameworkCore;
using Vinheria.Estoque.Models;

namespace Vinheria.Estoque.Data;

/// <summary>
/// Contexto do EF Core. Apenas MAPEIA as tabelas que já existem no Azure SQL
/// (criadas pelo database/ddl_agnello.sql): não há migrations e o módulo não cria nem altera o schema.
/// </summary>
public class EstoqueContext : DbContext
{
    public EstoqueContext(DbContextOptions<EstoqueContext> opcoes) : base(opcoes)
    {
    }

    public DbSet<Vinho> Vinhos => Set<Vinho>();

    public DbSet<TipoVinho> Tipos => Set<TipoVinho>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoVinho>(e =>
        {
            e.ToTable("TB_Tipo_Vinho", "dbo");
            e.HasKey(t => t.Id);
            e.Property(t => t.Id).HasColumnName("id_tipo").ValueGeneratedNever();
            e.Property(t => t.Nome).HasColumnName("nome").HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Vinho>(e =>
        {
            e.ToTable("TB_Vinho", "dbo");
            e.HasKey(v => v.Id);
            e.Property(v => v.Id).HasColumnName("id_vinho");
            e.Property(v => v.Nome).HasColumnName("nome").HasMaxLength(120).IsRequired();
            e.Property(v => v.IdTipo).HasColumnName("id_tipo");
            e.Property(v => v.Uva).HasColumnName("uva").HasMaxLength(150).IsRequired();
            e.Property(v => v.Pais).HasColumnName("pais").HasMaxLength(60).IsRequired();
            e.Property(v => v.Regiao).HasColumnName("regiao").HasMaxLength(60);
            e.Property(v => v.Safra).HasColumnName("safra");
            e.Property(v => v.TeorAlcoolico).HasColumnName("teor_alcoolico").HasPrecision(4, 1);
            e.Property(v => v.VolumeMl).HasColumnName("volume_ml");
            e.Property(v => v.Preco).HasColumnName("preco").HasPrecision(10, 2);
            e.Property(v => v.Estoque).HasColumnName("estoque");
            e.Property(v => v.Caracteristicas).HasColumnName("caracteristicas").HasMaxLength(200);
            e.Property(v => v.Descricao).HasColumnName("descricao").HasMaxLength(1000);
            e.Property(v => v.ImagemUrl).HasColumnName("imagem_url").HasMaxLength(300);
            e.Property(v => v.Ativo).HasColumnName("ativo");

            e.HasOne(v => v.Tipo)
                .WithMany()
                .HasForeignKey(v => v.IdTipo)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
