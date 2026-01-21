using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebVeterinaria.Models;

namespace WebVeterinaria.Controllers
{
    public class MovInventariosController : Controller
    {
        private readonly ClinicaVeterinariaContext _context;

        public MovInventariosController(ClinicaVeterinariaContext context)
        {
            _context = context;
        }

        // GET: MovInventarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.MovInventarios.ToListAsync());
        }

        // GET: MovInventarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movInventario = await _context.MovInventarios
                .FirstOrDefaultAsync(m => m.IdMovimiento == id);
            if (movInventario == null)
            {
                return NotFound();
            }

            return View(movInventario);
        }

        // GET: MovInventarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MovInventarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMovimiento,FechaHora,Tipo,IdProducto,Cantidad,Referencia,IdAtencion")] MovInventario movInventario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movInventario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movInventario);
        }

        // GET: MovInventarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movInventario = await _context.MovInventarios.FindAsync(id);
            if (movInventario == null)
            {
                return NotFound();
            }
            return View(movInventario);
        }

        // POST: MovInventarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMovimiento,FechaHora,Tipo,IdProducto,Cantidad,Referencia,IdAtencion")] MovInventario movInventario)
        {
            if (id != movInventario.IdMovimiento)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movInventario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovInventarioExists(movInventario.IdMovimiento))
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
            return View(movInventario);
        }

        // GET: MovInventarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movInventario = await _context.MovInventarios
                .FirstOrDefaultAsync(m => m.IdMovimiento == id);
            if (movInventario == null)
            {
                return NotFound();
            }

            return View(movInventario);
        }

        // POST: MovInventarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movInventario = await _context.MovInventarios.FindAsync(id);
            if (movInventario != null)
            {
                _context.MovInventarios.Remove(movInventario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovInventarioExists(int id)
        {
            return _context.MovInventarios.Any(e => e.IdMovimiento == id);
        }
    }
}
