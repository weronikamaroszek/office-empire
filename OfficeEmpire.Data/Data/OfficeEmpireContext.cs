using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Data.Data.CMS;
using OfficeEmpire.Data.Data.Store;

namespace OfficeEmpire.Data.Data
{
    public class OfficeEmpireContext : DbContext
    {
        public OfficeEmpireContext(DbContextOptions<OfficeEmpireContext> options)
           : base(options)
        {
        }
        public DbSet<News> News { get; set; } = default!;
        public DbSet<Side> Side { get; set; } = default!;
        public DbSet<ProductType> Type { get; set; } = default!;
        public DbSet<Product> Product { get; set; } = default!;
        public DbSet<Order> Order { get; set; } = default!;
        public DbSet<ReturnProduct> ReturnProduct { get; set; } = default!;
        public DbSet<Complaint> Complaint { get; set; } = default!;
        public DbSet<Promotion> Promotion { get; set; } = default!;
        public DbSet<Inventory> Inventory { get; set; } = default!;
        public DbSet<Supplier> Supplier { get; set; } = default!;
        public DbSet<Customer> Customer { get; set; } = default!;
        public DbSet<Subcategory> Subcategory { get; set; } = default!;
        public DbSet<SubSubcategory> SubSubcategory { get; set; } = default!;
        public DbSet<TextContent> TextContent { get; set; } = default!;

    }
}
