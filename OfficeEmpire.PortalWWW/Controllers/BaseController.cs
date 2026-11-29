using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OfficeEmpire.Data.Data;

namespace OfficeEmpire.PortalWWW.Controllers
{
    // Bazowy kontroler dziedziczony przez wszystkie kontrolery w aplikacji
    public class BaseController : Controller
    {
        // Kontekst bazy danych
        protected readonly OfficeEmpireContext _context;

        public BaseController(OfficeEmpireContext context)
        {
            _context = context;
        }

        // Metoda wykonywana przed każdą akcją (np. Index, Details itp.)
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Pobieram wszystkie teksty z bazy danych do słownika
            var texts = _context.TextContent.ToDictionary(x => x.Key, x => x.Value);

            // Ustawiam teksty do ViewBag, żeby mieć dostęp do nich w widokach (layout + strony)
            // ---------- Główne nagłówki ----------
            ViewBag.WeekdaysTime = texts.GetValueOrDefault("WeekdaysTime");
            ViewBag.FreeDelivery = texts.GetValueOrDefault("FreeDelivery");
            ViewBag.FastDelivery = texts.GetValueOrDefault("FastDelivery");
            ViewBag.EasyPayment = texts.GetValueOrDefault("EasyPayment");
            ViewBag.HomeDelivery = texts.GetValueOrDefault("HomeDelivery");

            // ---------- Tytuły sekcji ----------
            ViewBag.PhoneTitle = texts.GetValueOrDefault("PhoneTitle");
            ViewBag.FreeDeliveryTitle = texts.GetValueOrDefault("FreeDeliveryTitle");
            ViewBag.FastDeliveryTitle = texts.GetValueOrDefault("FastDeliveryTitle");
            ViewBag.EasyPaymentTitle = texts.GetValueOrDefault("EasyPaymentTitle");
            ViewBag.HomeDeliveryTitle = texts.GetValueOrDefault("HomeDeliveryTitle");

            // ---------- Kategorie główne ----------
            ViewBag.CategoryOffice = texts.GetValueOrDefault("CategoryOffice");
            ViewBag.CategoryCleaning = texts.GetValueOrDefault("CategoryCleaning");
            ViewBag.CategoryDrinksKitchen = texts.GetValueOrDefault("CategoryDrinksKitchen");
            ViewBag.CategorySchoolHobby = texts.GetValueOrDefault("CategorySchoolHobby");
            ViewBag.CategoryFurniture = texts.GetValueOrDefault("CategoryFurniture");
            ViewBag.CategorySafety = texts.GetValueOrDefault("CategorySafety");
            ViewBag.CategoryIT = texts.GetValueOrDefault("CategoryIT");
            ViewBag.CategoryInkToner = texts.GetValueOrDefault("CategoryInkToner");

            // ---------- Konto użytkownika ----------
            ViewBag.Account = texts.GetValueOrDefault("Account");
            ViewBag.Favorites = texts.GetValueOrDefault("Favorites");
            ViewBag.PurchaseHistory = texts.GetValueOrDefault("PurchaseHistory");
            ViewBag.Settings = texts.GetValueOrDefault("Settings");
            ViewBag.Cart = texts.GetValueOrDefault("Cart");
            ViewBag.MyAccount = texts.GetValueOrDefault("MyAccount");
            ViewBag.ToggleBusinessLabel = texts.GetValueOrDefault("ToggleBusinessLabel");
            ViewBag.ToggleBusinessNote = texts.GetValueOrDefault("ToggleBusinessNote");
            ViewBag.TogglePersonalLabel = texts.GetValueOrDefault("TogglePersonalLabel");
            ViewBag.TogglePersonalNote = texts.GetValueOrDefault("TogglePersonalNote");
            ViewBag.SearchPlaceholder = texts.GetValueOrDefault("SearchPlaceholder");

            // ---------- Dodatkowe korzyści ----------
            ViewBag.SectionExtrasTitle = texts.GetValueOrDefault("SectionExtrasTitle");
            ViewBag.BenefitFreeShipping = texts.GetValueOrDefault("BenefitFreeShipping");
            ViewBag.BenefitFastDelivery = texts.GetValueOrDefault("BenefitFastDelivery");
            ViewBag.BenefitBusinessPayment = texts.GetValueOrDefault("BenefitBusinessPayment");
            ViewBag.BenefitPersonalPayment = texts.GetValueOrDefault("BenefitPersonalPayment");

            ViewBag.ButtonBestsellers = texts.GetValueOrDefault("ButtonBestsellers");

            // ---------- Stopka: obsługa klienta ----------
            ViewBag.FooterCustomerServiceTitle = texts.GetValueOrDefault("FooterCustomerServiceTitle");
            ViewBag.FooterEmail = texts.GetValueOrDefault("FooterEmail");
            ViewBag.FooterPhone = texts.GetValueOrDefault("FooterPhone");
            ViewBag.FooterHours = texts.GetValueOrDefault("FooterHours");
            ViewBag.FooterShopAsTitle = texts.GetValueOrDefault("FooterShopAsTitle");
            ViewBag.FooterBusinessLabel = texts.GetValueOrDefault("FooterBusinessLabel");
            ViewBag.FooterBusinessNote = texts.GetValueOrDefault("FooterBusinessNote");
            ViewBag.FooterPersonalLabel = texts.GetValueOrDefault("FooterPersonalLabel");
            ViewBag.FooterPersonalNote = texts.GetValueOrDefault("FooterPersonalNote");

            // ---------- Stopka: sekcje ----------
            ViewBag.FooterShopWithUsTitle = texts.GetValueOrDefault("FooterShopWithUsTitle");
            ViewBag.FooterMyAccount = texts.GetValueOrDefault("FooterMyAccount");
            ViewBag.FooterTerms = texts.GetValueOrDefault("FooterTerms");
            ViewBag.FooterBecomeMember = texts.GetValueOrDefault("FooterBecomeMember");
            ViewBag.FooterReturns = texts.GetValueOrDefault("FooterReturns");
            ViewBag.FooterPrivacyPolicy = texts.GetValueOrDefault("FooterPrivacyPolicy");
            ViewBag.FooterCookies = texts.GetValueOrDefault("FooterCookies");
            ViewBag.FooterFAQ = texts.GetValueOrDefault("FooterFAQ");
            ViewBag.FooterAboutUs = texts.GetValueOrDefault("FooterAboutUs");

            // ---------- Stopka: marki i firma ----------
            ViewBag.FooterCategoriesTitle = texts.GetValueOrDefault("FooterCategoriesTitle");
            ViewBag.FooterBrandsTitle = texts.GetValueOrDefault("FooterBrandsTitle");
            ViewBag.FooterBrandViewAll = texts.GetValueOrDefault("FooterBrandViewAll");

            ViewBag.FooterCompanyLine1 = texts.GetValueOrDefault("FooterCompanyLine1");
            ViewBag.FooterCompanyLine2 = texts.GetValueOrDefault("FooterCompanyLine2");
            ViewBag.FooterCompanyLine3 = texts.GetValueOrDefault("FooterCompanyLine3");
            ViewBag.FooterCompanyLine4 = texts.GetValueOrDefault("FooterCompanyLine4");

            ViewBag.FooterBrandsTitle = texts.GetValueOrDefault("FooterBrandsTitle");
            ViewBag.FooterBrandAvery = texts.GetValueOrDefault("FooterBrandAvery");
            ViewBag.FooterBrandBallograf = texts.GetValueOrDefault("FooterBrandBallograf");
            ViewBag.FooterBrandCoffeeQueen = texts.GetValueOrDefault("FooterBrandCoffeeQueen");
            ViewBag.FooterBrandDell = texts.GetValueOrDefault("FooterBrandDell");
            ViewBag.FooterBrandDymo = texts.GetValueOrDefault("FooterBrandDymo");
            ViewBag.FooterBrandHP = texts.GetValueOrDefault("FooterBrandHP");
            ViewBag.FooterBrandKatrin = texts.GetValueOrDefault("FooterBrandKatrin");
            ViewBag.FooterBrandLogitech = texts.GetValueOrDefault("FooterBrandLogitech");
            ViewBag.FooterBrandViewAll = texts.GetValueOrDefault("FooterBrandViewAll");

            // ---------- Karuzela na stronie głównej ----------
            ViewBag.Carousel1_Title = texts.GetValueOrDefault("Carousel1_Title");
            ViewBag.Carousel1_Content = texts.GetValueOrDefault("Carousel1_Content");
            ViewBag.Carousel1_Button = texts.GetValueOrDefault("Carousel1_Button");

            ViewBag.Carousel2_Title = texts.GetValueOrDefault("Carousel2_Title");
            ViewBag.Carousel2_Content = texts.GetValueOrDefault("Carousel2_Content");
            ViewBag.Carousel2_Button = texts.GetValueOrDefault("Carousel2_Button");

            // ---------- Odnośnik do promocji ----------
            ViewBag.SeeOurPromotions = texts.GetValueOrDefault("SeeOurPromotions");

            // Kontynuuję wykonanie metody nadrzędnej
            base.OnActionExecuting(context);
        }
    }
}
