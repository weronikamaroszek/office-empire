using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.Store;

namespace OfficeEmpire.Intranet.Controllers
{
    public class SubSubcategoryController : Controller
    {
        private readonly OfficeEmpireContext _context;

        public SubSubcategoryController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // GET: SubSubcategory
        public async Task<IActionResult> Index()
        {
            return View(await _context.SubSubcategory.Include(s => s.Subcategory).ToListAsync());
        }

        // GET: SubSubcategory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subSubcategory = await _context.SubSubcategory
                .Include(s => s.Subcategory)
                .FirstOrDefaultAsync(m => m.IdSubSubcategory == id);

            if (subSubcategory == null)
            {
                return NotFound();
            }

            return View(subSubcategory);
        }

        // GET: SubSubcategory/Create
        public IActionResult Create()
        {
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name");
            return View();
        }

        // POST: SubSubcategory/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSubSubcategory,Name,Description,IdSubcategory")] SubSubcategory subSubcategory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subSubcategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name", subSubcategory.IdSubcategory);
            return View(subSubcategory);
        }

        // GET: SubSubcategory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subSubcategory = await _context.SubSubcategory.FindAsync(id);
            if (subSubcategory == null)
            {
                return NotFound();
            }
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name", subSubcategory.IdSubcategory);
            return View(subSubcategory);
        }

        // POST: SubSubcategory/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdSubSubcategory,Name,Description,IdSubcategory")] SubSubcategory subSubcategory)
        {
            if (id != subSubcategory.IdSubSubcategory)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subSubcategory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubSubcategoryExists(subSubcategory.IdSubSubcategory))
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
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name", subSubcategory.IdSubcategory);
            return View(subSubcategory);
        }

        // GET: SubSubcategory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subSubcategory = await _context.SubSubcategory
                .Include(s => s.Subcategory)
                .FirstOrDefaultAsync(m => m.IdSubSubcategory == id);
            if (subSubcategory == null)
            {
                return NotFound();
            }

            return View(subSubcategory);
        }

        // POST: SubSubcategory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subSubcategory = await _context.SubSubcategory.FindAsync(id);
            if (subSubcategory != null)
            {
                _context.SubSubcategory.Remove(subSubcategory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SubSubcategoryExists(int id)
        {
            return _context.SubSubcategory.Any(e => e.IdSubSubcategory == id);
        }
    }
}