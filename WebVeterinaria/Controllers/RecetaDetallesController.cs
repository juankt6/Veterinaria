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
    public class RecetaDetallesController : Controller
    {
        private readonly ClinicaVeterinariaContext _context;

        public RecetaDetallesController(ClinicaVeterinariaContext context)
        {
            _context = context;
        }

        // GET: RecetaDetalles
        public async Task<IActionResult> Index()
        {
            return View(await _context.RecetaDetalles.ToListAsync());
        }

        // GET: RecetaDetalles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recetaDetalle = await _context.RecetaDetalles
                .FirstOrDefaultAsync(m => m.IdRecetaDetalle == id);
            if (recetaDetalle == null)
            {
                return NotFound();
            }

            return View(recetaDetalle);
        }

        // GET: RecetaDetalles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RecetaDetalles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdRecetaDetalle,IdReceta,IdMedicamento,Dosis,Frecuencia,Duracion,Via")] RecetaDetalle recetaDetalle)
        {
            if (ModelState.IsValid)
            {
                _context.Add(recetaDetalle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(recetaDetalle);
        }

        // GET: RecetaDetalles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recetaDetalle = await _context.RecetaDetalles.FindAsync(id);
            if (recetaDetalle == null)
            {
                return NotFound();
            }
            return View(recetaDetalle);
        }

        // POST: RecetaDetalles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdRecetaDetalle,IdReceta,IdMedicamento,Dosis,Frecuencia,Duracion,Via")] RecetaDetalle recetaDetalle)
        {
            if (id != recetaDetalle.IdRecetaDetalle)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recetaDetalle);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecetaDetalleExists(recetaDetalle.IdRecetaDetalle))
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
            return View(recetaDetalle);
        }

        // GET: RecetaDetalles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recetaDetalle = await _context.RecetaDetalles
                .FirstOrDefaultAsync(m => m.IdRecetaDetalle == id);
            if (recetaDetalle == null)
            {
                return NotFound();
            }

            return View(recetaDetalle);
        }

        // POST: RecetaDetalles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recetaDetalle = await _context.RecetaDetalles.FindAsync(id);
            if (recetaDetalle != null)
            {
                _context.RecetaDetalles.Remove(recetaDetalle);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecetaDetalleExists(int id)
        {
            return _context.RecetaDetalles.Any(e => e.IdRecetaDetalle == id);
        }
    }
}
