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
    public class EspecialidadVetsController : Controller
    {
        private readonly ClinicaVeterinariaContext _context;

        public EspecialidadVetsController(ClinicaVeterinariaContext context)
        {
            _context = context;
        }

        // GET: EspecialidadVets
        public async Task<IActionResult> Index()
        {
            return View(await _context.EspecialidadVets.ToListAsync());
        }

        // GET: EspecialidadVets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var especialidadVet = await _context.EspecialidadVets
                .FirstOrDefaultAsync(m => m.IdEspecialidad == id);
            if (especialidadVet == null)
            {
                return NotFound();
            }

            return View(especialidadVet);
        }

        // GET: EspecialidadVets/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EspecialidadVets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdEspecialidad,Nombre")] EspecialidadVet especialidadVet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(especialidadVet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(especialidadVet);
        }

        // GET: EspecialidadVets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var especialidadVet = await _context.EspecialidadVets.FindAsync(id);
            if (especialidadVet == null)
            {
                return NotFound();
            }
            return View(especialidadVet);
        }

        // POST: EspecialidadVets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdEspecialidad,Nombre")] EspecialidadVet especialidadVet)
        {
            if (id != especialidadVet.IdEspecialidad)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(especialidadVet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EspecialidadVetExists(especialidadVet.IdEspecialidad))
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
            return View(especialidadVet);
        }

        // GET: EspecialidadVets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var especialidadVet = await _context.EspecialidadVets
                .FirstOrDefaultAsync(m => m.IdEspecialidad == id);
            if (especialidadVet == null)
            {
                return NotFound();
            }

            return View(especialidadVet);
        }

        // POST: EspecialidadVets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var especialidadVet = await _context.EspecialidadVets.FindAsync(id);
            if (especialidadVet != null)
            {
                _context.EspecialidadVets.Remove(especialidadVet);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EspecialidadVetExists(int id)
        {
            return _context.EspecialidadVets.Any(e => e.IdEspecialidad == id);
        }
    }
}
