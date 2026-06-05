using System.ComponentModel.DataAnnotations;
using LilaBloom.Core.Enums;

namespace LilaBloom.Core.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaModificacion { get; internal set; } = DateTime.UtcNow;
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public TipoCategoria Tipo { get; set; }
        public int UsuarioId { get; internal set; }
        public Usuario Usuario { get; set; } = null!;
        public int EstadoId { get; set; }
        public Estado Estado { get; set; } = null!;
        public ICollection<Contacto> Contactos { get; set; } = new List<Contacto>();
        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
        public ICollection<Objetivo> Objetivos { get; set; } = new List<Objetivo>();
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
        public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
    }
}
