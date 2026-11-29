using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;

namespace OfficeEmpire.PortalWWW.ViewComponents
{
    public class PromotionsListComponent : ViewComponent
    {
        private readonly OfficeEmpireContext _context;

        public PromotionsListComponent(OfficeEmpireContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Pobierz wszystkie promocje które się jeszcze nie skończyły (aktualne + przyszłe)
            var promotions = await _context.Promotion
                .Include(p => p.Product)
                .ThenInclude(p => p!.Supplier)
                .Where(p => p.EndDate >= DateTime.Now.Date)
                .OrderBy(p => p.StartDate)
                .ToListAsync();

            // Wyciągnij produkty z promocji
            var products = promotions.Select(p => p.Product).Where(p => p != null).ToList();

            ViewBag.Promotions = promotions;

            return View("PromotionsListComponent", products);
        }
    }
}