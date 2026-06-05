using LilaBloom.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LilaBloom.Data.Configurations
{
    public class ObjetivoConfiguration : IEntityTypeConfiguration<Objetivo>
    {
        public void Configure(EntityTypeBuilder<Objetivo> builder)
        {
            ////  OBJETIVO
            builder.HasOne(o => o.Usuario)
                .WithMany(u => u.Objetivos)
                .HasForeignKey(o => o.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Categoria)
                .WithMany(c => c.Objetivos)
                .HasForeignKey(o => o.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Estado)
                .WithMany(e => e.Objetivos)
                .HasForeignKey(o => o.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
