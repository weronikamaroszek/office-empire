using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace OfficeEmpire.Data.Data.Store
{
    public class Order
    {
        [Key]
        public int IdOrder { get; set; }


        [Required(ErrorMessage = "Select the customer")]
        [ForeignKey("Customer")]
        [Display(Name = "Customer")]
        public int? IdCustomer { get; set; }
        public Customer? Customer { get; set; }


        [Required(ErrorMessage = "Select a product")]
        [ForeignKey("Product")]
        [Display(Name = "Product")]
        public int? IdProduct { get; set; }
        public Product? Product { get; set; }


        [Required(ErrorMessage = "Enter quantity")]
        public required int Quantity { get; set; }


        [Required(ErrorMessage = "Enter total price")]
        [Column(TypeName = "money")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }


        [Required(ErrorMessage = "Enter order date")]
        [DataType(DataType.Date)]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
