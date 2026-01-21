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
    public class VacunacionesController : Controller
    {
        private readonly ClinicaVeterinariaContext _context;

        public VacunacionesController(ClinicaVeterinariaContext context)
        {
            _context = context;
        }

        // GET: Vacunaciones
        public async Task<IActionResult> Index()
        {
            return View(await _context.Vacunacions.ToListAsync());
        }

        // GET: Vacunaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vacunacion = await _context.Vacunacions
                .FirstOrDefaultAsync(m => m.IdVacunacion == id);
            if (vacunacion == null)
            {
                return NotFound();
            }

            return View(vacunacion);
        }

        // GET: Vacunaciones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Vacunaciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdVacunacion,IdPaciente,IdVacuna,IdAtencion,FechaAplicacion,ProximaFecha,Lote")] Vacunacion vacunacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vacunacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vacunacion);
        }

        // GET: Vacunaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vacunacion = await _context.Vacunacions.FindAsync(id);
            if (vacunacion == null)
            {
                return NotFound();
            }
            return View(vacunacion);
        }

        // POST: Vacunaciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdVacunacion,IdPaciente,IdVacuna,IdAtencion,FechaAplicacion,ProximaFecha,Lote")] Vacunacion vacunacion)
        {
            if (id != vacunacion.IdVacunacion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vacunacion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VacunacionExists(vacunacion.IdVacunacion))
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
            return View(vacunacion);
        }

        // GET: Vacunaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vacunacion = await _context.Vacunacions
                .FirstOrDefaultAsync(m => m.IdVacunacion == id);
            if (vacunacion == null)
            {
                return NotFound();
            }

            return View(vacunacion);
        }

        // POST: Vacunaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vacunacion = await _context.Vacunacions.FindAsync(id);
            if (vacunacion != null)
            {
                _context.Vacunacions.Remove(vacunacion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VacunacionExists(int id)
        {
            return _context.Vacunacions.Any(e => e.IdVacunacion == id);
        }
    }
}
