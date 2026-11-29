using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.Store;

namespace OfficeEmpire.Intranet.Controllers
{
    public class ComplaintController : Controller
    {
        private readonly OfficeEmpireContext _context;

        public ComplaintController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // GET: Complaint
        public async Task<IActionResult> Index()
        {
            var officeEmpireIntranetContext = _context.Complaint.Include(c => c.Customer).Include(c => c.Product);
            return View(await officeEmpireIntranetContext.ToListAsync());
        }

        // GET: Complaint/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var complaint = await _context.Complaint
                .Include(c => c.Customer)
                .Include(c => c.Product)
                .FirstOrDefaultAsync(m => m.IdComplaint == id);
            if (complaint == null)
            {
                return NotFound();
            }

            return View(complaint);
        }

        // GET: Complaint/Create
        public IActionResult Create()
        {
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email");
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code");
            return View();
        }

        // POST: Complaint/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdComplaint,IdCustomer,IdProduct,ComplaintDate,ComplaintDescription")] Complaint complaint)
        {
            if (ModelState.IsValid)
            {
                _context.Add(complaint);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email", complaint.IdCustomer);
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code", complaint.IdProduct);
            return View(complaint);
        }

        // GET: Complaint/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var complaint = await _context.Complaint.FindAsync(id);
            if (complaint == null)
            {
                return NotFound();
            }
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email", complaint.IdCustomer);
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code", complaint.IdProduct);
            return View(complaint);
        }

        // POST: Complaint/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdComplaint,IdCustomer,IdProduct,ComplaintDate,ComplaintDescription")] Complaint complaint)
        {
            if (id != complaint.IdComplaint)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(complaint);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ComplaintExists(complaint.IdComplaint))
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
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email", complaint.IdCustomer);
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code", complaint.IdProduct);
            return View(complaint);
        }

        // GET: Complaint/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var complaint = await _context.Complaint
                .Include(c => c.Customer)
                .Include(c => c.Product)
                .FirstOrDefaultAsync(m => m.IdComplaint == id);
            if (complaint == null)
            {
                return NotFound();
            }

            return View(complaint);
        }

        // POST: Complaint/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var complaint = await _context.Complaint.FindAsync(id);
            if (complaint != null)
            {
                _context.Complaint.Remove(complaint);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ComplaintExists(int id)
        {
            return _context.Complaint.Any(e => e.IdComplaint == id);
        }
    }
}
