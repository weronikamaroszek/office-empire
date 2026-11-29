using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.Store;


namespace OfficeEmpire.Intranet.Controllers
{
    public class ReturnProductController : Controller
    {
        private readonly OfficeEmpireContext _context;

        public ReturnProductController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // GET: ReturnProduct
        public async Task<IActionResult> Index()
        {
            var officeEmpireIntranetContext = _context.ReturnProduct.Include(r => r.Customer).Include(r => r.Product);
            return View(await officeEmpireIntranetContext.ToListAsync());
        }

        // GET: ReturnProduct/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnProduct = await _context.ReturnProduct
                .Include(r => r.Customer)
                .Include(r => r.Product)
                .FirstOrDefaultAsync(m => m.IdReturn == id);
            if (returnProduct == null)
            {
                return NotFound();
            }

            return View(returnProduct);
        }

        // GET: ReturnProduct/Create
        public IActionResult Create()
        {
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email");
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code");
            return View();
        }

        // POST: ReturnProduct/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdReturn,IdCustomer,IdProduct,Quantity,ReturnDate,Reason")] ReturnProduct returnProduct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(returnProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email", returnProduct.IdCustomer);
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code", returnProduct.IdProduct);
            return View(returnProduct);
        }

        // GET: ReturnProduct/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnProduct = await _context.ReturnProduct.FindAsync(id);
            if (returnProduct == null)
            {
                return NotFound();
            }
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email", returnProduct.IdCustomer);
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code", returnProduct.IdProduct);
            return View(returnProduct);
        }

        // POST: ReturnProduct/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdReturn,IdCustomer,IdProduct,Quantity,ReturnDate,Reason")] ReturnProduct returnProduct)
        {
            if (id != returnProduct.IdReturn)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(returnProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReturnProductExists(returnProduct.IdReturn))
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
            ViewData["IdCustomer"] = new SelectList(_context.Customer, "IdCustomer", "Email", returnProduct.IdCustomer);
            ViewData["IdProduct"] = new SelectList(_context.Product, "IdProduct", "Code", returnProduct.IdProduct);
            return View(returnProduct);
        }

        // GET: ReturnProduct/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var returnProduct = await _context.ReturnProduct
                .Include(r => r.Customer)
                .Include(r => r.Product)
                .FirstOrDefaultAsync(m => m.IdReturn == id);
            if (returnProduct == null)
            {
                return NotFound();
            }

            return View(returnProduct);
        }

        // POST: ReturnProduct/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var returnProduct = await _context.ReturnProduct.FindAsync(id);
            if (returnProduct != null)
            {
                _context.ReturnProduct.Remove(returnProduct);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReturnProductExists(int id)
        {
            return _context.ReturnProduct.Any(e => e.IdReturn == id);
        }
    }
}
