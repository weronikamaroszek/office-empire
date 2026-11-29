using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;

namespace OfficeEmpire.PortalWWW.ViewComponents
{
    public class SubcategoriesMenuComponent : ViewComponent
    {
        private readonly OfficeEmpireContext _context;

        public SubcategoriesMenuComponent(OfficeEmpireContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int productTypeId)
        {
            var subcategories = await _context.Subcategory
                .Include(s => s.SubSubcategories)
                .Where(s => s.IdProductType == productTypeId)
                .ToListAsync();

            return View("SubcategoriesMenuComponent", subcategories);
        }
    }
}