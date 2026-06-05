using System.ComponentModel.DataAnnotations;

namespace LilaBloom.Core.Entities
{
    public class Contacto
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; internal set; } = DateTime.UtcNow;
        [MaxLength(100)]
        public required string Nombre { get; set; } = string.Empty;
        [MaxLength(100)]
        public required string PrimerApellido { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? SegundoApellido { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        [EmailAddress]
        [MaxLength(255)]
        public string? CorreoElectronico { get; set; }
        [Phone]
        [MaxLength(20)]
        public string? Telefono { get; set; }
        [MaxLength(255)]
        public string? Direccion { get; set; }
        [MaxLength(1000)]
        public string? Notas { get; set; }
        public bool UltimoContacto { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        public int EstadoId { get; set; }
        public Estado Estado { get; set; } = null!;
    }
}
