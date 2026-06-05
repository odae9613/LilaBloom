using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LilaBloom.Core.Entities;

namespace LilaBloom.Data.Configurations
{
    public class NotaConfiguration : IEntityTypeConfiguration<Nota>
    {
        public void Configure(EntityTypeBuilder<Nota> builder)
        {
            ////  NOTA
            builder.HasOne(n => n.Usuario)
                .WithMany(u => u.Notas)
                .HasForeignKey(n => n.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Categoria)
                .WithMany(c => c.Notas)
                .HasForeignKey(n => n.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Estado)
                .WithMany(e => e.Notas)
                .HasForeignKey(n => n.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
