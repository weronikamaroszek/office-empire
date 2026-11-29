using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data;
using OfficeEmpire.Data.Data.Store;
using OfficeEmpire.PortalWWW.Models;

namespace OfficeEmpire.PortalWWW.Controllers
{
    public class StoreController : BaseController
    {

        public StoreController(OfficeEmpireContext context) : base(context)
        {
        }

        // Wyświetlam produkty według typu
        public async Task<IActionResult> Index(int? id)
        {
            // Pobieram teksty z bazy
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.BrowseProducts = texts.GetValueOrDefault("BrowseProducts");
            ViewBag.days = texts.GetValueOrDefault("days");
            ViewBag.Buy = texts.GetValueOrDefault("Buy");


            ViewBag.ModelType = await _context.Type.ToListAsync();    // Lista typów produktów     

            if (id == null)
            {
                id = 1; // Domyślne ID typu
            }

            // Pobieram produkty danego typu
            var productsOfAGivenType = await _context.Product
                .Where(p => p.IdProductType == id)
                .ToListAsync();

            return View(productsOfAGivenType);
        }

        // Wyświetlam podkategorie i pod-podkategorie danego typu
        public async Task<IActionResult> Subcategories(int id)
        {
            ViewBag.ModelType = await _context.Type.ToListAsync();

            var subcategories = await _context.Subcategory
                .Include(s => s.SubSubcategories)
                .Where(s => s.IdProductType == id)
                .ToListAsync();

            ViewBag.Subcategories = subcategories;

            return View("Index", new List<OfficeEmpire.Data.Data.Store.Product>()); 
        }


        // Wyświetlam produkty z konkretnej pod-podkategorii
        public async Task<IActionResult> Products(int id)
        {
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.BrowseProducts = texts.GetValueOrDefault("BrowseProducts");
            ViewBag.days = texts.GetValueOrDefault("days");
            ViewBag.Buy = texts.GetValueOrDefault("Buy");

            ViewBag.ModelType = await _context.Type.ToListAsync();


            var products = await _context.Product
                .Include(p => p.Supplier)
                .Where(p => p.IdSubSubcategory == id)
                .ToListAsync();

            var subSubcategory = await _context.SubSubcategory
                .Include(s => s.Subcategory)
                .ThenInclude(s => s!.ProductType)
                .FirstOrDefaultAsync(s => s.IdSubSubcategory == id);

            if (subSubcategory != null)
            {
                ViewBag.CurrentSubSubcategory = subSubcategory;
                ViewBag.CurrentSubcategory = subSubcategory.Subcategory;
                ViewBag.CurrentProductType = subSubcategory.Subcategory?.ProductType;
            }

            return View("Index", products);
        }


        // Dodanie produktu do koszyka (symulacja)
        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity)
        {
            return Json(new { success = true, message = "Product added to cart" });
        }


        // Dodanie/Usunięcie produktu z ulubionych (symulacja)
        [HttpPost]
        public IActionResult ToggleFavorite(int productId)
        {
            
            return Json(new { success = true });
        }


        // Szczegóły wybranego produktu
        public async Task<IActionResult> ProductDetails(int id) //to jest id produktu, którego szczegóły mam wyświetlić
        {
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.Freereturnshippingonthisitem = texts.GetValueOrDefault("Freereturnshippingonthisitem");
            ViewBag.days = texts.GetValueOrDefault("days");
            ViewBag.Incltax = texts.GetValueOrDefault("Incltax");
            ViewBag.Buy = texts.GetValueOrDefault("Buy");


            var product = await _context.Product
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.IdProduct == id);

            if (product == null)
                return NotFound();

            var inventory = await _context.Inventory
                .FirstOrDefaultAsync(i => i.IdProduct == id);

            ViewBag.Inventory = inventory;

            return View(product);
        }

        // Widok koszyka (bez danych)
        public IActionResult Cart()
        {
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.ShoppingCart = texts.GetValueOrDefault("ShoppingCart");
            ViewBag.Checkout = texts.GetValueOrDefault("Checkout");

            return View();
        }

        // Widok ulubionych
        public IActionResult Favorites()
        {
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.MyFavorites = texts.GetValueOrDefault("MyFavorites");

            return View();
        }

        // Wyświetlenie produktów z aktywnymi promocjami
        public async Task<IActionResult> Promotions()
        {
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.PromotionsText = texts.GetValueOrDefault("PromotionsText");
            ViewBag.Savemoney = texts.GetValueOrDefault("Savemoney");
            ViewBag.delivery = texts.GetValueOrDefault("delivery");
            ViewBag.ComingSoon = texts.GetValueOrDefault("ComingSoon");
            ViewBag.Buy = texts.GetValueOrDefault("Buy");
            ViewBag.NoPromotions = texts.GetValueOrDefault("NoPromotions");
            ViewBag.backsoon = texts.GetValueOrDefault("backsoon");
            ViewBag.Browse = texts.GetValueOrDefault("Browse");


            ViewBag.ModelType = await _context.Type.ToListAsync();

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

            return View(products);
        }

        // Wyświetlenie formularza zamówienia
        [HttpGet]
        public IActionResult Checkout()
        {
            var model = new CheckoutViewModel();

            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.ShippingInformation = texts.GetValueOrDefault("ShippingInformation");
            ViewBag.PlaceOrder = texts.GetValueOrDefault("PlaceOrder");
            ViewBag.OrderSummary = texts.GetValueOrDefault("OrderSummary");
            ViewBag.Total = texts.GetValueOrDefault("Total");


            if (TempData["CartData"] != null)
            {
                model.CartItemsJson = TempData["CartData"]?.ToString() ?? string.Empty;
                TempData.Keep("CartData"); // Zachowaj na POST
            }

            return View(model);
        }

        // Obsługa wysłania formularza zamówienia
        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var cartJsonString = model.CartItemsJson;
                if (string.IsNullOrEmpty(cartJsonString) && TempData["CartData"] != null)
                {
                    cartJsonString = TempData["CartData"]?.ToString() ?? string.Empty;
                }

                var cartItems = new List<CartItem>(); 

                if (!string.IsNullOrEmpty(cartJsonString))
                {
                    // Używam JavaScript do przekazania danych
                    cartItems.Add(new CartItem { Id = 1, Name = "Test", Price = 10, Quantity = 1 });
                }

                if (cartItems == null || !cartItems.Any())
                {
                    ModelState.AddModelError("", "Cart is empty");
                    return View(model);
                }

                var existingCustomer = await _context.Customer
                    .FirstOrDefaultAsync(c => c.Email == model.Email);

                Customer customer;

                if (existingCustomer != null)
                {
                    existingCustomer.FirstName = model.FirstName;
                    existingCustomer.LastName = model.LastName;
                    existingCustomer.PhoneNumber = model.PhoneNumber;
                    existingCustomer.Address = model.Address;
                    existingCustomer.Notes = model.Notes ?? string.Empty;

                    customer = existingCustomer;
                    _context.Customer.Update(customer);
                }
                else
                {
                    // Utworz nowego uzytkownika
                    customer = new OfficeEmpire.Data.Data.Store.Customer
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        Notes = model.Notes ?? string.Empty
                    };

                    _context.Customer.Add(customer);
                }

                await _context.SaveChangesAsync();

                //Utworz order dla kazdego produktu w wozku
                foreach (var item in cartItems)
                {
                    var order = new OfficeEmpire.Data.Data.Store.Order
                    {
                        IdCustomer = customer.IdCustomer,
                        IdProduct = item.Id,
                        Quantity = item.Quantity,
                        TotalAmount = item.Price * item.Quantity,
                        OrderDate = DateTime.Now
                    };

                    _context.Order.Add(order);
                }

                await _context.SaveChangesAsync();

                return RedirectToAction("OrderSuccess", new { customerId = customer.IdCustomer });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error processing order. Please try again.");
                return View(model);
            }
        }


        // Potwierdzenie zamówienia po sukcesie
        [HttpGet]
        public async Task<IActionResult> OrderSuccess(int customerId)
        {
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            ViewBag.OrderPlaced = texts.GetValueOrDefault("OrderPlaced");
            ViewBag.Thankyouforshopping = texts.GetValueOrDefault("Thankyouforshopping");
            ViewBag.OrderDetails = texts.GetValueOrDefault("OrderDetails");
            ViewBag.CustomerInformation = texts.GetValueOrDefault("CustomerInformation");
            ViewBag.Notes = texts.GetValueOrDefault("Notes");
            ViewBag.OrderedItems = texts.GetValueOrDefault("OrderedItems");
            ViewBag.Quantity = texts.GetValueOrDefault("Quantity");
            ViewBag.ContinueShopping = texts.GetValueOrDefault("ContinueShopping");


            var customer = await _context.Customer
                .FirstOrDefaultAsync(c => c.IdCustomer == customerId);

            if (customer == null)
            {
                return NotFound();
            }

            var recentOrders = await _context.Order
                .Include(o => o.Product)
                .Where(o => o.IdCustomer == customerId &&
                           o.OrderDate >= DateTime.Now.AddMinutes(-5))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.Customer = customer;
            ViewBag.TotalAmount = recentOrders.Sum(o => o.TotalAmount);

            return View(recentOrders);
        }

        // Rozpoczęcie procesu checkout z danymi z localStorage
        [HttpPost]
        public IActionResult StartCheckout(string cartData)
        {
            
            TempData["CartData"] = cartData;
            return RedirectToAction("Checkout");
        }

    }
}
