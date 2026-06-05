using LilaBloom.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LilaBloom.Data.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            // Configuración de la relación entre Usuario y Rol
            builder.HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict);

            // ÍNDICE ÚNICO PARA CORREO ELECTRÓNICO Y NOMBRE DE USUARIO
            builder.HasIndex(u => u.CorreoElectronico)
                .IsUnique();

            builder.HasIndex(u => u.NombreUsuario)
                .IsUnique();
        }
    }
}
