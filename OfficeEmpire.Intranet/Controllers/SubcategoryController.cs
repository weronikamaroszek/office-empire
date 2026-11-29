using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.Store;

namespace OfficeEmpire.Intranet.Controllers
{
    public class SubcategoryController : Controller
    {
        private readonly OfficeEmpireContext _context;

        public SubcategoryController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // GET: Subcategory
        public async Task<IActionResult> Index()
        {
            return View(await _context.Subcategory.Include(s => s.ProductType).ToListAsync());
        }

        // GET: Subcategory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subcategory = await _context.Subcategory
                .Include(s => s.ProductType)
                .FirstOrDefaultAsync(m => m.IdSubcategory == id);

            if (subcategory == null)
            {
                return NotFound();
            }

            return View(subcategory);
        }

        // GET: Subcategory/Create
        public IActionResult Create()
        {
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name");
            return View();
        }

        // POST: Subcategory/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSubcategory,Name,Description,IdProductType")] Subcategory subcategory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subcategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name", subcategory.IdProductType);
            return View(subcategory);
        }

        // GET: Subcategory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subcategory = await _context.Subcategory.FindAsync(id);
            if (subcategory == null)
            {
                return NotFound();
            }
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name", subcategory.IdProductType);
            return View(subcategory);
        }

        // POST: Subcategory/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdSubcategory,Name,Description,IdProductType")] Subcategory subcategory)
        {
            if (id != subcategory.IdSubcategory)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subcategory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubcategoryExists(subcategory.IdSubcategory))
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
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name", subcategory.IdProductType);
            return View(subcategory);
        }

        // GET: Subcategory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subcategory = await _context.Subcategory
                .Include(s => s.ProductType)
                .FirstOrDefaultAsync(m => m.IdSubcategory == id);
            if (subcategory == null)
            {
                return NotFound();
            }

            return View(subcategory);
        }

        // POST: Subcategory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subcategory = await _context.Subcategory.FindAsync(id);
            if (subcategory != null)
            {
                _context.Subcategory.Remove(subcategory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubcategoryExists(int id)
        {
            return _context.Subcategory.Any(e => e.IdSubcategory == id);
        }
    }
}