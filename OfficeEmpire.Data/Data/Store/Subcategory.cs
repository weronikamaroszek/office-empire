using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OfficeEmpire.Data.Data.Store
{
    public class Subcategory
    {
        [Key]
        public int IdSubcategory { get; set; }

        [Required(ErrorMessage = "Enter the subcategory name")]
        [MaxLength(30, ErrorMessage = "The subcategory name can contain a maximum of 30 characters")]
        public required string Name { get; set; }

        public string? Description { get; set; } = string.Empty;

        // Relation to ProductType
        [ForeignKey("ProductType")]
        [Required(ErrorMessage = "Select a product type")]
        [Display(Name = "Product Type")]
        public int IdProductType { get; set; }
        public ProductType? ProductType { get; set; }

        // Collection of products in this subcategory
        public ICollection<Product> Products { get; } = new List<Product>();
        public ICollection<SubSubcategory> SubSubcategories { get; } = new List<SubSubcategory>();
    }
}