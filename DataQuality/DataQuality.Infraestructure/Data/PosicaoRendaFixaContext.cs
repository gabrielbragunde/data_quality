using DataQuality.Core.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DataQuality.Infraestructure.Data
{
    public class RendaFixaContext : DbContext
    {
        public RendaFixaContext(DbContextOptions<RendaFixaContext> options)
            : base(options)
        {
        }

        public DbSet<PosicaoRendaFixaTerceiros> PosicoesRendaFixaTerceiros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PosicaoRendaFixaTerceiros>(entity =>
            {
                entity.ToTable("posicoes_renda_fixa_terceiros");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Documento)
                      .HasColumnName("documento")
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.Papel)
                      .HasColumnName("papel")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Emissor)
                      .HasColumnName("emissor")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Indexador)
                      .HasColumnName("indexador")
                      .HasMaxLength(50);

                entity.Property(e => e.PrecoCurva)
                      .HasColumnName("preco_curva")
                      .HasColumnType("numeric(18,6)")
                      .IsRequired();

                entity.Property(e => e.PrecoMercado)
                      .HasColumnName("preco_mercado")
                      .HasColumnType("numeric(18,6)");

                entity.Property(e => e.Vencimento)
                      .HasColumnName("vencimento")
                      .HasColumnType("date")
                      .IsRequired();

                entity.Property(e => e.DataCompra)
                      .HasColumnName("data_compra")
                      .HasColumnType("date")
                      .IsRequired();

                entity.Property(e => e.DataCriacao)
                      .HasColumnName("data_criacao")
                      .HasColumnType("timestamp")
                      .HasDefaultValueSql("NOW()");

                entity.Property(e => e.Ativo)
                      .HasColumnName("ativo")
                      .HasDefaultValue(true);
            });
        }
    }
}