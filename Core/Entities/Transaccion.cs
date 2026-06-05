namespace LilaBloom.Core.Entities
{
    public class Transaccion
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; internal set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; internal set; } = DateTime.UtcNow;
        public required string Titulo { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public string? Descripcion { get; set; }
        public string Tipo { get; set; } = "Gasto"; // Ingreso o Gasto
        public bool Favorito { get; set; } = false;
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        public int EstadoId { get; set; }
        public Estado Estado { get; set; } = null!;

    }
}
