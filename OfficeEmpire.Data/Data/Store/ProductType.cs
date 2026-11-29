using System.ComponentModel.DataAnnotations;


namespace OfficeEmpire.Data.Data.Store
{
    public class ProductType
    {
        [Key]
        public int IdProductType { get; set; } //Type of products


        [Required(ErrorMessage = "Enter the type of product")]
        [MaxLength(30, ErrorMessage = "The type of product can contain a maximum of 30 characters")]
        public required string Name { get; set; }


        public string? Description { get; set; } = string.Empty;


        //This handles a one-to-many relationship (A product has one type. A type has many products)
        //On the "many" side - A type has many products of that type

        public ICollection<Product> Product { get; } = new List<Product>();


        //One product type can have many subcategories
        public ICollection<Subcategory> Subcategories { get; } = new List<Subcategory>();
    }
}
