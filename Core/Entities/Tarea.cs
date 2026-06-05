using System.ComponentModel.DataAnnotations;
using LilaBloom.Core.Enums;

namespace LilaBloom.Core.Entities
{
    public class Tarea
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; internal set; } = DateTime.UtcNow;
        [MaxLength(200)]
        public required string Titulo { get; set; }
        public string? Descripcion { get; set; }
        public bool Completado { get; set; }
        public bool Favorito { get; set; }
        public Prioridad Prioridad { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        public int EstadoId { get; set; }
        public Estado Estado { get; set; } = null!;
    }
}
