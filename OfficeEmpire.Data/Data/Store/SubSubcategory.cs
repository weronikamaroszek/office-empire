using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OfficeEmpire.Data.Data.Store
{
    public class SubSubcategory
    {
        [Key]
        public int IdSubSubcategory { get; set; }

        [Required(ErrorMessage = "Enter the sub-subcategory name")]
        [MaxLength(30, ErrorMessage = "The sub-subcategory name can contain a maximum of 30 characters")]
        public required string Name { get; set; }

        public string? Description { get; set; } = string.Empty;

        // Relation to Subcategory
        [ForeignKey("Subcategory")]
        [Required(ErrorMessage = "Select a subcategory")]
        [Display(Name = "Subcategory")]
        public int IdSubcategory { get; set; }
        public Subcategory? Subcategory { get; set; }

        // Collection of products in this sub-subcategory
        public ICollection<Product> Products { get; } = new List<Product>();
    }
}