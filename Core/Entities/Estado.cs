using System.ComponentModel.DataAnnotations;

namespace LilaBloom.Core.Entities
{
    public class Estado
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; internal set; } = DateTime.UtcNow;
        [MaxLength(50)]
        public required string Nombre { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Descripcion { get; set; } = string.Empty;
        public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
        public ICollection<Contacto> Contactos { get; set; } = new List<Contacto>();
        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
        public ICollection<Objetivo> Objetivos { get; set; } = new List<Objetivo>();
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
        public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
