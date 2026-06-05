using System.Reflection.Emit;
using LilaBloom.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace LilaBloom.Data.Contexts
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Rol> Roles { get; set; } = null!;
        public DbSet<Categoria> Categorias { get; set; } = null!;
        public DbSet<Estado> Estados { get; set; } = null!;
        public DbSet<Contacto> Contactos { get; set; }
        public DbSet<Evento> Eventos { get; set; } = null!;
        public DbSet<Nota> Notas { get; set; } = null!;
        public DbSet<Objetivo> Objetivos { get; set; } = null!;
        public DbSet<Tarea> Tareas { get; set; } = null!;
        public DbSet<Transaccion> Transacciones { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        }
    }
}

