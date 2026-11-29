using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace OfficeEmpire.Data.Data.Store
{
    public class Product
    {
        [Key]
        public int IdProduct { get; set; }


        [Required(ErrorMessage = "Enter the code of product")]
        public required string Code { get; set; }


        [Required(ErrorMessage = "Enter the name of product")]
        public required string Name { get; set; }


        [Required(ErrorMessage = "Enter the price of product")]
        [Column(TypeName = "Money")]
        public decimal Price { get; set; }


        [Display(Name = "Select photo")]
        public string? PhotoUrl { get; set; } = string.Empty;


        public string? Description { get; set; } = string.Empty;


        //This handles a one-to-many relationship (A product has one type. A type has many products)
        //Code on the "one" side – a product has one type

        [ForeignKey("ProductType")]
        public int? IdProductType { get; set; }
        public ProductType? ProductType { get; set; } //Reference

        //New relationship with Subcategory
        [ForeignKey("Subcategory")]
        [Display(Name = "Subcategory")]
        public int? IdSubcategory { get; set; }
        public Subcategory? Subcategory { get; set; }


        [ForeignKey("Supplier")]
        [Display(Name = "Supplier")]
        public int? IdSupplier { get; set; }
        public Supplier? Supplier { get; set; }


        [ForeignKey("SubSubcategory")]
        [Display(Name = "Sub-Subcategory")]
        public int? IdSubSubcategory { get; set; }
        public SubSubcategory? SubSubcategory { get; set; }
    }
}
