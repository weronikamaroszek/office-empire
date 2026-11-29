using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;

namespace OfficeEmpire.PortalWWW.ViewComponents
{
    public class BreadcrumbComponent : ViewComponent
    {
        private readonly OfficeEmpireContext _context;

        public BreadcrumbComponent(OfficeEmpireContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? subSubcategoryId = null, int? productId = null)
        {
            OfficeEmpire.Data.Data.Store.SubSubcategory? subSubcategory = null;

            if (productId.HasValue)
            {
                // Dla ProductDetails - pobierz produkt z hierarchią
                var product = await _context.Product
                    .Include(p => p.SubSubcategory)
                    .ThenInclude(s => s!.Subcategory)
                    .ThenInclude(s => s!.ProductType)
                    .FirstOrDefaultAsync(p => p.IdProduct == productId);

                subSubcategory = product?.SubSubcategory;
            }
            else if (subSubcategoryId.HasValue)
            {
                // Dla listy produktów
                subSubcategory = await _context.SubSubcategory
                    .Include(s => s.Subcategory)
                    .ThenInclude(s => s!.ProductType)
                    .FirstOrDefaultAsync(s => s.IdSubSubcategory == subSubcategoryId);
            }

            return View("BreadcrumbComponent", subSubcategory);
        }
    }
}