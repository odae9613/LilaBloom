using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LilaBloom.Core.Entities;

namespace LilaBloom.Data.Configurations
{
    public class ContactoConfiguration : IEntityTypeConfiguration<Contacto>
    {
        public void Configure(EntityTypeBuilder<Contacto> builder) 
        {
            ////  CONTACTO
            builder.HasOne(c => c.Usuario)
                .WithMany(u => u.Contactos)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Categoria)
                .WithMany(ca => ca.Contactos)
                .HasForeignKey(c => c.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Estado)
                .WithMany(e => e.Contactos)
                .HasForeignKey(c => c.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
