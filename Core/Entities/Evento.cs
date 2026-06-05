using System.ComponentModel.DataAnnotations;

namespace LilaBloom.Core.Entities
{
    public class Evento
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; internal set; } = DateTime.UtcNow;
        [MaxLength(200)]
        public required string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFinal { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFinal { get; set; }
        public string? Ubicacion { get; set; }
        public bool Favorito { get; set; } = false;
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; } = null!;
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; } = null!;
        public int EstadoId { get; set; }
        public Estado Estado { get; set; } = null!;
    }
}
