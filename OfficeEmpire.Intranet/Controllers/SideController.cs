using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.CMS;

namespace OfficeEmpire.Intranet.Controllers
{
    public class SideController : Controller
    {
        private readonly OfficeEmpireContext _context;

        public SideController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // GET: Side
        public async Task<IActionResult> Index()
        {
            return View(await _context.Side.ToListAsync());
        }

        // GET: Side/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var side = await _context.Side
                .FirstOrDefaultAsync(m => m.IdSide == id);
            if (side == null)
            {
                return NotFound();
            }

            return View(side);
        }

        // GET: Side/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Side/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSide,LinkTitle,Title,Content,Position")] Side side)
        {
            if (ModelState.IsValid)
            {
                _context.Add(side);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(side);
        }

        // GET: Side/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var side = await _context.Side.FindAsync(id);
            if (side == null)
            {
                return NotFound();
            }
            return View(side);
        }

        // POST: Side/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdSide,LinkTitle,Title,Content,Position")] Side side)
        {
            if (id != side.IdSide)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(side);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SideExists(side.IdSide))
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
            return View(side);
        }

        // GET: Side/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var side = await _context.Side
                .FirstOrDefaultAsync(m => m.IdSide == id);
            if (side == null)
            {
                return NotFound();
            }

            return View(side);
        }

        // POST: Side/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var side = await _context.Side.FindAsync(id);
            if (side != null)
            {
                _context.Side.Remove(side);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SideExists(int id)
        {
            return _context.Side.Any(e => e.IdSide == id);
        }
    }
}
