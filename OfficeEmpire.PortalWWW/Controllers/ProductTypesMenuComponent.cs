using OfficeEmpire.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OfficeEmpire.PortalWWW.Controllers
{
    public class ProductTypesMenuComponent : ViewComponent
    {
        private readonly OfficeEmpireContext _context;

        public ProductTypesMenuComponent(OfficeEmpireContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("ProductTypesMenuComponent", await _context.Type.ToListAsync());
        }
    }
}