using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.PortalWWW.Models;

namespace OfficeEmpire.PortalWWW.Controllers;

    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, OfficeEmpireContext context) : base(context)
        {
            _logger = logger;
        }

        // Action for the homepage.
        public async Task <IActionResult> Index(int? id)//jako parametr funkcja dostaje id strony, któr? klikni?to
    {

        // ?aduj? wszystkie strony boczne (menu) z bazy – sortuj? po pozycji
        ViewBag.ModelSide =
            (
            from side in _context.Side//dla kazdej strony z bazy danych context 
            orderby side.Position //posortowanej wzgleden pozycji
            select side//pobieram strone
            ).ToList();
        //ViewBag.ModelSide = await _context.Side.OrderBy(s => s.Position).ToListAsync();

        ViewBag.ModelNews =
            (
            from news in _context.News
            where news.Position == 1 || news.Position == 2
            orderby news.Position
            select news
            ).ToList();       

        if (id == null) //id jest nullem przy pierwszym uruchomieniu i wtedy wy?wietlamy stron? o id=1
            {
                id = 11; 
            }
            //asynchronicznie odnajduje w bazie danych strone o danym id
            var item=await _context.Side.FindAsync(id);
            //odnalezion? stron? o danym id przekazujemy do widoku do wy?wietlenia
            return View(item);  // Returns the Index.cshtml view 
            //jak funkcja nazywa si? index to stron? te? przekazujemy do widoku i nazwie index
    }

    // Action for the "About Company" page.
    public IActionResult AboutCompany()
    {
        return View();
    }

    // Action for handling application errors.

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
