using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LilaBloom.Core.Entities;
using LilaBloom.Data.Contexts;

namespace LilaBloom.Controllers
{
    public class ObjetivosController : Controller
    {
        private readonly MyDbContext _context;

        public ObjetivosController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Objetivos
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.Objetivos.Include(o => o.Categoria).Include(o => o.Estado).Include(o => o.Usuario);
            return View(await myDbContext.ToListAsync());
        }

        // GET: Objetivos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var objetivo = await _context.Objetivos
                .Include(o => o.Categoria)
                .Include(o => o.Estado)
                .Include(o => o.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (objetivo == null)
            {
                return NotFound();
            }

            return View(objetivo);
        }

        // GET: Objetivos/Create
        public IActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre");
            ViewData["EstadoId"] = new SelectList(_context.Estados, "Id", "Id");
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id");
            return View();
        }

        // POST: Objetivos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaCreacion,FechaActualizacion,Titulo,Descripcion,Progreso,FechaLimite,Favorito,Completado,UsuarioId,CategoriaId,EstadoId")] Objetivo objetivo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(objetivo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", objetivo.CategoriaId);
            ViewData["EstadoId"] = new SelectList(_context.Estados, "Id", "Id", objetivo.EstadoId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", objetivo.UsuarioId);
            return View(objetivo);
        }

        // GET: Objetivos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var objetivo = await _context.Objetivos.FindAsync(id);
            if (objetivo == null)
            {
                return NotFound();
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", objetivo.CategoriaId);
            ViewData["EstadoId"] = new SelectList(_context.Estados, "Id", "Id", objetivo.EstadoId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", objetivo.UsuarioId);
            return View(objetivo);
        }

        // POST: Objetivos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaCreacion,FechaActualizacion,Titulo,Descripcion,Progreso,FechaLimite,Favorito,Completado,UsuarioId,CategoriaId,EstadoId")] Objetivo objetivo)
        {
            if (id != objetivo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(objetivo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ObjetivoExists(objetivo.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", objetivo.CategoriaId);
            ViewData["EstadoId"] = new SelectList(_context.Estados, "Id", "Id", objetivo.EstadoId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", objetivo.UsuarioId);
            return View(objetivo);
        }

        // GET: Objetivos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var objetivo = await _context.Objetivos
                .Include(o => o.Categoria)
                .Include(o => o.Estado)
                .Include(o => o.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (objetivo == null)
            {
                return NotFound();
            }

            return View(objetivo);
        }

        // POST: Objetivos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var objetivo = await _context.Objetivos.FindAsync(id);
            if (objetivo != null)
            {
                _context.Objetivos.Remove(objetivo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ObjetivoExists(int id)
        {
            return _context.Objetivos.Any(e => e.Id == id);
        }
    }
}
