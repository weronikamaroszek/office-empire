using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.CMS;

namespace OfficeEmpire.Intranet.Controllers
{
    public class TextContentController : Controller
    {
        private readonly OfficeEmpireContext _context;

        public TextContentController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // GET: TextContent
        public async Task<IActionResult> Index()
        {
            return View(await _context.TextContent.ToListAsync());
        }

        // GET: TextContent/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var textContent = await _context.TextContent
                .FirstOrDefaultAsync(m => m.Id == id);
            if (textContent == null)
            {
                return NotFound();
            }

            return View(textContent);
        }

        // GET: TextContent/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TextContent/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Key,Value")] TextContent textContent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(textContent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(textContent);
        }

        // GET: TextContent/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var textContent = await _context.TextContent.FindAsync(id);
            if (textContent == null)
            {
                return NotFound();
            }
            return View(textContent);
        }

        // POST: TextContent/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Key,Value")] TextContent textContent)
        {
            if (id != textContent.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(textContent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TextContentExists(textContent.Id))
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
            return View(textContent);
        }

        // GET: TextContent/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var textContent = await _context.TextContent
                .FirstOrDefaultAsync(m => m.Id == id);
            if (textContent == null)
            {
                return NotFound();
            }

            return View(textContent);
        }

        // POST: TextContent/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var textContent = await _context.TextContent.FindAsync(id);
            if (textContent != null)
            {
                _context.TextContent.Remove(textContent);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TextContentExists(int id)
        {
            return _context.TextContent.Any(e => e.Id == id);
        }
    }
}
