using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.Store;
using ClosedXML.Excel;
using System.IO;




namespace OfficeEmpire.Intranet.Controllers
{
    public class ProductController : Controller
    {
        private readonly OfficeEmpireContext _context;

        public ProductController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            var officeEmpireIntranetContext = _context.Product
                .Include(p => p.ProductType)
                .Include(p => p.Supplier)
                .Include(p => p.Subcategory)
                .Include(p => p.SubSubcategory);
            return View(await officeEmpireIntranetContext.ToListAsync());
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product
                .Include(p => p.ProductType)
                .Include(p => p.Supplier)
                .Include(p => p.Subcategory)
                .Include(p => p.SubSubcategory)
                .FirstOrDefaultAsync(m => m.IdProduct == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name");
            ViewData["IdSupplier"] = new SelectList(_context.Supplier, "IdSupplier", "SupplierName");
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name");
            ViewData["IdSubSubcategory"] = new SelectList(_context.SubSubcategory, "IdSubSubcategory", "Name"); 
            return View();
        }

        // POST: Product/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdProduct,Code,Name,Price,PhotoUrl,Description,IdProductType,IdSupplier,IdSubcategory,IdSubSubcategory")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name", product.IdProductType);
            ViewData["IdSupplier"] = new SelectList(_context.Supplier, "IdSupplier", "SupplierName", product.IdSupplier);
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name", product.IdSubcategory);
            ViewData["IdSubSubcategory"] = new SelectList(_context.SubSubcategory, "IdSubSubcategory", "Name", product.IdSubSubcategory); 
            return View(product);
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name", product.IdProductType);
            ViewData["IdSupplier"] = new SelectList(_context.Supplier, "IdSupplier", "SupplierName", product.IdSupplier);
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name", product.IdSubcategory);
            ViewData["IdSubSubcategory"] = new SelectList(_context.SubSubcategory, "IdSubSubcategory", "Name", product.IdSubSubcategory); 
            return View(product);
        }

        // POST: Product/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdProduct,Code,Name,Price,PhotoUrl,Description,IdProductType,IdSupplier,IdSubcategory,IdSubSubcategory")] Product product)
        {
            if (id != product.IdProduct)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.IdProduct))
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
            ViewData["IdProductType"] = new SelectList(_context.Type, "IdProductType", "Name", product.IdProductType);
            ViewData["IdSupplier"] = new SelectList(_context.Supplier, "IdSupplier", "SupplierName", product.IdSupplier);
            ViewData["IdSubcategory"] = new SelectList(_context.Subcategory, "IdSubcategory", "Name", product.IdSubcategory);
            ViewData["IdSubSubcategory"] = new SelectList(_context.SubSubcategory, "IdSubSubcategory", "Name", product.IdSubSubcategory); 
            return View(product);
        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product
                .Include(p => p.ProductType)
                .Include(p => p.Supplier)
                .Include(p => p.Subcategory)
                .Include(p => p.SubSubcategory)
                .FirstOrDefaultAsync(m => m.IdProduct == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Product.FindAsync(id);
            if (product != null)
            {
                _context.Product.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Product.Any(e => e.IdProduct == id);
        }


        public async Task<IActionResult> ExportToExcel()
        {
            var products = await _context.Product
                .Include(p => p.ProductType)
                .Include(p => p.Supplier)
                .Include(p => p.Subcategory)
                .Include(p => p.SubSubcategory)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Products");

            // Nagłówki
            worksheet.Cell(1, 1).Value = "Code";
            worksheet.Cell(1, 2).Value = "Name";
            worksheet.Cell(1, 3).Value = "Price";
            worksheet.Cell(1, 4).Value = "Supplier";
            worksheet.Cell(1, 5).Value = "Product Type";
            worksheet.Cell(1, 6).Value = "Subcategory";
            worksheet.Cell(1, 7).Value = "Sub-Subcategory";

            // Dane
            for (int i = 0; i < products.Count; i++)
            {
                var p = products[i];
                worksheet.Cell(i + 2, 1).Value = p.Code;
                worksheet.Cell(i + 2, 2).Value = p.Name;
                worksheet.Cell(i + 2, 3).Value = p.Price;
                worksheet.Cell(i + 2, 4).Value = p.Supplier?.SupplierName;
                worksheet.Cell(i + 2, 5).Value = p.ProductType?.Name;
                worksheet.Cell(i + 2, 6).Value = p.Subcategory?.Name;
                worksheet.Cell(i + 2, 7).Value = p.SubSubcategory?.Name;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Products.xlsx");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportFromExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please upload a valid Excel file.";
                return RedirectToAction(nameof(Index));
            }

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);
            var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

            foreach (var row in rows)
            {
                var product = new Product
                {
                    Code = row.Cell(1).GetString(),
                    Name = row.Cell(2).GetString(),
                    Price = decimal.Parse(row.Cell(3).GetString()),
                    // 👇 UWAGA: tu możesz dodać własne mapowania np. po nazwie dostawcy
                    Description = "Imported from Excel"
                };

                _context.Product.Add(product);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Products imported successfully!";
            return RedirectToAction(nameof(Index));
        }


    }
}
