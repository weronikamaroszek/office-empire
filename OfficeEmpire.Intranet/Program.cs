using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using OfficeEmpire.Data.Data;
using Microsoft.Extensions.DependencyInjection;
using OfficeEmpire.Intranet.Data;
using OfficeEmpire.Intranet.Models; // <-- Klasa użytkownika (ApplicationUser)

var builder = WebApplication.CreateBuilder(args);

// KONFIGURACJA BAZY DANYCH dla INTRANETU (z Identity)
builder.Services.AddDbContext<OfficeEmpireIntranetContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OfficeEmpireIntranetContext") 
    ?? throw new InvalidOperationException("Connection string 'OfficeEmpireIntranetContext' not found.")));

// KONFIGURACJA BAZY DANYCH dla PORTALU KLIENTA (np. sklep, produkty)
builder.Services.AddDbContext<OfficeEmpireContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OfficeEmpireContext") 
    ?? throw new InvalidOperationException("Connection string 'OfficeEmpireContext' not found.")));

// DODAJE ASP.NET Core Identity
// Umożliwia logowanie, rejestrację, hasła, sesje itd.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // nie wymagamy potwierdzania maila
})
.AddRoles<IdentityRole>() // <-- dodajemy wsparcie dla ról (Admin, Employee itd.)
.AddEntityFrameworkStores<OfficeEmpireIntranetContext>(); // <-- Identity korzysta z naszej bazy Intranetu

// Cały intranet wymaga zalogowania (wyjątki oznaczone [AllowAnonymous]: logowanie, rejestracja, strona błędu)
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Dodaje obsługę kontrolerów i widoków (standard MVC)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// KONFIGURACJA PIPELINE APLIKACJI (jak ma działać aplikacja podczas działania)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // pokaż stronę błędu zamiast crasha
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts(); // bezpieczeństwo (HTTPS Strict Transport Security)
}

app.UseHttpsRedirection(); // przekierowanie na HTTPS
app.UseStaticFiles(); // pozwala korzystać z CSS, JS, zdjęć itd

app.UseRouting();  // włącza routing URL (np. /Home/Index)


app.UseAuthentication();


app.UseAuthorization();  // WAŻNE – włącza obsługę logowania


// AUTOMATYCZNE TWORZENIE RÓL i przykładowego ADMINA
// (działa przy każdym starcie aplikacji – tylko jeśli ich nie ma)

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "Employee" };
    foreach (var role in roles)
    {
        // Tworzymy rolę tylko jeśli jeszcze nie istnieje
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Tworzymy przykładowego admina
    var adminEmail = "admin@office.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var user = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "User",
            EmailConfirmed = true // pomijamy weryfikację emaila
        };

        var result = await userManager.CreateAsync(user, "Admin123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
}

// MAPOWANIE DOMYŚLNEJ TRASY (np. /Home/Index)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages(); // <-- to obsłuży /Identity/Account/Login itd.


app.Run();
