using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace OfficeEmpire.Data.Data.Store
{
    public class ReturnProduct
    {
        [Key]
        public int IdReturn { get; set; }


        [Required(ErrorMessage = "Select the customer")]
        [ForeignKey("Customer")]
        public int? IdCustomer { get; set; }
        public Customer? Customer { get; set; }


        // Association with the product
        [Required(ErrorMessage = "Select the product to return")]
        [ForeignKey("Product")]
        public int? IdProduct { get; set; }
        public Product? Product { get; set; }



        [Required(ErrorMessage = "Enter quantity")]
        public required int Quantity { get; set; } = 1;


        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Return Date")]
        public DateTime ReturnDate { get; set; } = DateTime.Now;



        [Required(ErrorMessage = "Enter reason for return")]
        [MaxLength(500, ErrorMessage = "Reason can be up to 500 characters")]
        [Display(Name = "Reason for return")]
        public string? Reason { get; set; } = string.Empty;
    }
}
