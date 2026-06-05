using LilaBloom.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LilaBloom.Data.Configurations
{
    public class TransaccionConfiguration : IEntityTypeConfiguration<Transaccion>
    {
        public void Configure(EntityTypeBuilder<Transaccion> builder)
        {
            ////  TRANSACCIONES
            builder.Property(t => t.Monto)
                .HasPrecision(18, 2);

            builder.HasOne(t => t.Usuario)
                .WithMany(u => u.Transacciones)
                .HasForeignKey(t => t.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Categoria)
                .WithMany(c => c.Transacciones)
                .HasForeignKey(t => t.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Estado)
                .WithMany(e => e.Transacciones)
                .HasForeignKey(t => t.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}