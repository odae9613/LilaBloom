using System.ComponentModel.DataAnnotations;

namespace LilaBloom.Core.Entities
{
    public class Nota
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; internal set; } = DateTime.UtcNow;
        [MaxLength(200)]
        public required string Titulo { get; set; }
        public string Contenido { get; set; } = string.Empty;
        public bool Favorito { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; } = null!;
        public int EstadoId { get; set; }
        public Estado Estado { get; set; } = null!;
    }
}
