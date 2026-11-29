using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OfficeEmpire.Intranet.Models;
using OfficeEmpire.Data.Data.Store;
using OfficeEmpire.Data.Data.CMS;

namespace OfficeEmpire.Intranet.Data
{
    public class OfficeEmpireIntranetContext : IdentityDbContext<ApplicationUser>
    {
        public OfficeEmpireIntranetContext (DbContextOptions<OfficeEmpireIntranetContext> options)
            : base(options)
        {
        }

        public DbSet<OfficeEmpire.Data.Data.Store.Subcategory> Subcategory { get; set; } = default!;
        public DbSet<OfficeEmpire.Data.Data.Store.SubSubcategory> SubSubcategory { get; set; } = default!;
        public DbSet<OfficeEmpire.Data.Data.CMS.TextContent> TextContent { get; set; } = default!;
        public DbSet<Attachment> Attachments { get; set; } = default!;

    }
}
