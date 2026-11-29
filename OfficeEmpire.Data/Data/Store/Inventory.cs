using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace OfficeEmpire.Data.Data.Store
{
    public class Inventory
    {
        [Key]
        public int IdInventory { get; set; }


        [Required(ErrorMessage = "Enter quantity available")] //How many units are available in stock
        [Display(Name = "Quantity Available")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be 0 or more")]
        public required int QuantityAvailable { get; set; }


        [Required(ErrorMessage = "Enter minimum stock level")] //Minimum number of units before a low stock alert.
        [Display(Name = "Minimum Stock Level")]
        [Range(0, int.MaxValue, ErrorMessage = "Minimum stock level must be 0 or more")]
        public required int MinimumStockLevel { get; set; }


        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;


        // Powiązanie z produktem
        [Required(ErrorMessage = "Select a product")]
        [ForeignKey("Product")]
        [Display(Name = "Product")]
        public int? IdProduct { get; set; }
        public Product? Product { get; set; }
    }
}
