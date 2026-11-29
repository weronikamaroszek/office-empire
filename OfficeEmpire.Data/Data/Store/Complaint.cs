using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace OfficeEmpire.Data.Data.Store
{
    public class Complaint
    {
        [Key]
        public int IdComplaint { get; set; }


        [Required(ErrorMessage = "Select the customer")]
        [ForeignKey("Customer")]
        [Display(Name = "Customer")]
        public int? IdCustomer { get; set; }
        public Customer? Customer { get; set; }


        // Association with the product
        [Required(ErrorMessage = "Select the product for complaint")]
        [ForeignKey("Product")]
        [Display(Name = "Product")]
        public int? IdProduct { get; set; }
        public Product? Product { get; set; }


        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Complaint Date")]
        public DateTime ComplaintDate { get; set; } = DateTime.Now;


        [Required(ErrorMessage = "Enter description of complaint")]
        [MaxLength(1000, ErrorMessage = "Complaint description can be up to 1000 characters")]
        [Display(Name = "Complaint Description")]
        public string? ComplaintDescription { get; set; } = string.Empty;
    }
}
