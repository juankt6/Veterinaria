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
    public class AtencionesController : Controller
    {
        private readonly ClinicaVeterinariaContext _context;

        public AtencionesController(ClinicaVeterinariaContext context)
        {
            _context = context;
        }

        // GET: Atenciones
        public async Task<IActionResult> Index()
        {
            var clinicaVeterinariaContext = _context.Atencions.Include(a => a.IdCitaNavigation).Include(a => a.IdPacienteNavigation).Include(a => a.IdVeterinarioNavigation);
            return View(await clinicaVeterinariaContext.ToListAsync());
        }

        // GET: Atenciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atencion = await _context.Atencions
                .Include(a => a.IdCitaNavigation)
                .Include(a => a.IdPacienteNavigation)
                .Include(a => a.IdVeterinarioNavigation)
                .FirstOrDefaultAsync(m => m.IdAtencion == id);
            if (atencion == null)
            {
                return NotFound();
            }

            return View(atencion);
        }

        // GET: Atenciones/Create
        public IActionResult Create()
        {
            ViewData["IdCita"] = new SelectList(_context.Cita, "IdCita", "IdCita");
            ViewData["IdPaciente"] = new SelectList(_context.Pacientes, "IdPaciente", "IdPaciente");
            ViewData["IdVeterinario"] = new SelectList(_context.Veterinarios, "IdVeterinario", "IdVeterinario");
            return View();
        }

        // POST: Atenciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAtencion,IdCita,IdPaciente,IdVeterinario,FechaHora,TemperaturaC,PesoKg,FrecCardiaca,FrecResp,Observacion")] Atencion atencion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(atencion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCita"] = new SelectList(_context.Cita, "IdCita", "IdCita", atencion.IdCita);
            ViewData["IdPaciente"] = new SelectList(_context.Pacientes, "IdPaciente", "IdPaciente", atencion.IdPaciente);
            ViewData["IdVeterinario"] = new SelectList(_context.Veterinarios, "IdVeterinario", "IdVeterinario", atencion.IdVeterinario);
            return View(atencion);
        }

        // GET: Atenciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atencion = await _context.Atencions.FindAsync(id);
            if (atencion == null)
            {
                return NotFound();
            }
            ViewData["IdCita"] = new SelectList(_context.Cita, "IdCita", "IdCita", atencion.IdCita);
            ViewData["IdPaciente"] = new SelectList(_context.Pacientes, "IdPaciente", "IdPaciente", atencion.IdPaciente);
            ViewData["IdVeterinario"] = new SelectList(_context.Veterinarios, "IdVeterinario", "IdVeterinario", atencion.IdVeterinario);
            return View(atencion);
        }

        // POST: Atenciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAtencion,IdCita,IdPaciente,IdVeterinario,FechaHora,TemperaturaC,PesoKg,FrecCardiaca,FrecResp,Observacion")] Atencion atencion)
        {
            if (id != atencion.IdAtencion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(atencion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AtencionExists(atencion.IdAtencion))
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
            ViewData["IdCita"] = new SelectList(_context.Cita, "IdCita", "IdCita", atencion.IdCita);
            ViewData["IdPaciente"] = new SelectList(_context.Pacientes, "IdPaciente", "IdPaciente", atencion.IdPaciente);
            ViewData["IdVeterinario"] = new SelectList(_context.Veterinarios, "IdVeterinario", "IdVeterinario", atencion.IdVeterinario);
            return View(atencion);
        }

        // GET: Atenciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var atencion = await _context.Atencions
                .Include(a => a.IdCitaNavigation)
                .Include(a => a.IdPacienteNavigation)
                .Include(a => a.IdVeterinarioNavigation)
                .FirstOrDefaultAsync(m => m.IdAtencion == id);
            if (atencion == null)
            {
                return NotFound();
            }

            return View(atencion);
        }

        // POST: Atenciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var atencion = await _context.Atencions.FindAsync(id);
            if (atencion != null)
            {
                _context.Atencions.Remove(atencion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AtencionExists(int id)
        {
            return _context.Atencions.Any(e => e.IdAtencion == id);
        }
    }
}
