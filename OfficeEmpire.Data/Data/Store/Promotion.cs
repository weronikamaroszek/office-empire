using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;


namespace OfficeEmpire.Data.Data.Store
{
    public class Promotion
    {
        [Key]
        public int IdPromotion { get; set; }


        [Required(ErrorMessage = "Enter the promotion name")]
        [MaxLength(100, ErrorMessage = "Promotion name can be up to 100 characters")]
        [Display(Name = "Promotion Name")]
        public required string PromotionName { get; set; }


        [MaxLength(500, ErrorMessage = "Description can be up to 500 characters")]
        [Display(Name = "Description")]
        public required string Description { get; set; }


        [Required(ErrorMessage = "Enter discount percentage")]
        [Precision(5, 2)] // <-- TUTAJ DODANE!
        [Range(0, 100, ErrorMessage = "Discount must be between 0% and 100%")]
        [Display(Name = "Discount Percentage")]
        public decimal DiscountPercent { get; set; }


        [Required(ErrorMessage = "Enter the start date")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }


        [Required(ErrorMessage = "Enter the end date")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }


        // Association with the product
        [Required(ErrorMessage = "Select the product for promotion")]
        [ForeignKey("Product")]
        [Display(Name = "Product")]
        public int? IdProduct { get; set; }
        public Product? Product { get; set; }
    }
}
