using System.ComponentModel.DataAnnotations;
using LilaBloom.Core.Enums;

namespace LilaBloom.Core.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; internal set; } = DateTime.UtcNow;
        [MaxLength(50)]
        public required string Nombre { get; set; } = string.Empty;
        [MaxLength(50)]
        public required string NombreUsuario { get; set; } = string.Empty;
        public string PrimerApellido { get; set; } = string.Empty;
        public string? SegundoApellido { get; set; } = string.Empty;
        public DateTime? FechaNacimiento { get; set; }
        public int Edad
        {
            get
            {
                var hoy = DateTime.Today;
                if (FechaNacimiento.HasValue)
                {
                    var edad = hoy.Year - FechaNacimiento.Value.Year;
                    if (FechaNacimiento.Value.Date > hoy.AddYears(-edad)) edad--;
                    return edad;
                }
                return 0;
            }
        }
        public string? LugarNacimiento { get; set; }
        public string? Nacionalidad { get; set; }
        [EmailAddress]
        [MaxLength(150)]
        public required string CorreoElectronico { get; set; } = string.Empty;
        public Genero Genero { get; set; } = Genero.Otro;
        public int RolId { get; set; }
        public Rol? Rol { get; set; } = null!;
        public required string Password { get; set; } = string.Empty;
        public string? FotoPerfil { get; set; }
        public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
        public ICollection<Contacto> Contactos { get; set; } = new List<Contacto>();
        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
        public ICollection<Objetivo> Objetivos { get; set; } = new List<Objetivo>();
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
        public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
        public int EstadoId { get; set; }
        public Estado Estado { get; set; } = null!;
    }
}
