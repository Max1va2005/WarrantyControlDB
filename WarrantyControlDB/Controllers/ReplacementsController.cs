using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarrantyControlDB.Data;
using WarrantyControlDB.Models;

namespace WarrantyControlDB.Controllers
{
    public class ReplacementsController : Controller
    {
        private readonly WarrantyControlDbContext _context;

        public ReplacementsController(WarrantyControlDbContext context)
        {
            _context = context;
        }

        // GET: Replacements
        // GET: Replacements
        public async Task<IActionResult> Index(string searchString)
        {
            var replacements = _context.Replacements
                .Include(r => r.NewComponent)
                .Include(r => r.OldComponent)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                replacements = replacements.Where(r =>
                    r.NewComponent.Name.Contains(searchString) ||
                    r.OldComponent.Name.Contains(searchString) ||
                    r.Reason.Contains(searchString));
            }

            return View(await replacements.ToListAsync());
        }

        // GET: Replacements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var replacement = await _context.Replacements
                .Include(r => r.NewComponent)
                .Include(r => r.OldComponent)
                .FirstOrDefaultAsync(m => m.ReplacementId == id);
            if (replacement == null)
            {
                return NotFound();
            }

            return View(replacement);
        }

        // GET: Replacements/Create
        public IActionResult Create()
        {
            ViewData["NewComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId");
            ViewData["OldComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId");
            return View();
        }

        // POST: Replacements/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReplacementId,OldComponentId,NewComponentId,ReplacementDate,Reason")] Replacement replacement)
        {
            if (ModelState.IsValid)
            {
                _context.Add(replacement);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["NewComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId", replacement.NewComponentId);
            ViewData["OldComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId", replacement.OldComponentId);
            return View(replacement);
        }

        // GET: Replacements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var replacement = await _context.Replacements.FindAsync(id);
            if (replacement == null)
            {
                return NotFound();
            }
            ViewData["NewComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId", replacement.NewComponentId);
            ViewData["OldComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId", replacement.OldComponentId);
            return View(replacement);
        }

        // POST: Replacements/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReplacementId,OldComponentId,NewComponentId,ReplacementDate,Reason")] Replacement replacement)
        {
            if (id != replacement.ReplacementId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(replacement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReplacementExists(replacement.ReplacementId))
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
            ViewData["NewComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId", replacement.NewComponentId);
            ViewData["OldComponentId"] = new SelectList(_context.Components, "ComponentId", "ComponentId", replacement.OldComponentId);
            return View(replacement);
        }

        // GET: Replacements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var replacement = await _context.Replacements
                .Include(r => r.NewComponent)
                .Include(r => r.OldComponent)
                .FirstOrDefaultAsync(m => m.ReplacementId == id);
            if (replacement == null)
            {
                return NotFound();
            }

            return View(replacement);
        }

        // POST: Replacements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var replacement = await _context.Replacements.FindAsync(id);
            if (replacement != null)
            {
                _context.Replacements.Remove(replacement);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReplacementExists(int id)
        {
            return _context.Replacements.Any(e => e.ReplacementId == id);
        }
    }
}
