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
    public class VwStockActualesController : Controller
    {
        private readonly ClinicaVeterinariaContext _context;

        public VwStockActualesController(ClinicaVeterinariaContext context)
        {
            _context = context;
        }

        // GET: VwStockActuales
        public async Task<IActionResult> Index()
        {
            return View(await _context.VwStockActual.ToListAsync());
        }

        // GET: VwStockActuales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vwStockActual = await _context.VwStockActual
                .FirstOrDefaultAsync(m => m.IdProducto == id);
            if (vwStockActual == null)
            {
                return NotFound();
            }

            return View(vwStockActual);
        }

        // GET: VwStockActuales/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: VwStockActuales/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdProducto,Codigo,Nombre,Unidad,StockMinimo,StockActual")] VwStockActual vwStockActual)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vwStockActual);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vwStockActual);
        }

        // GET: VwStockActuales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vwStockActual = await _context.VwStockActual.FindAsync(id);
            if (vwStockActual == null)
            {
                return NotFound();
            }
            return View(vwStockActual);
        }

        // POST: VwStockActuales/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdProducto,Codigo,Nombre,Unidad,StockMinimo,StockActual")] VwStockActual vwStockActual)
        {
            if (id != vwStockActual.IdProducto)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vwStockActual);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VwStockActualExists(vwStockActual.IdProducto))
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
            return View(vwStockActual);
        }

        // GET: VwStockActuales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vwStockActual = await _context.VwStockActual
                .FirstOrDefaultAsync(m => m.IdProducto == id);
            if (vwStockActual == null)
            {
                return NotFound();
            }

            return View(vwStockActual);
        }

        // POST: VwStockActuales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vwStockActual = await _context.VwStockActual.FindAsync(id);
            if (vwStockActual != null)
            {
                _context.VwStockActual.Remove(vwStockActual);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VwStockActualExists(int id)
        {
            return _context.VwStockActual.Any(e => e.IdProducto == id);
        }
    }
}
