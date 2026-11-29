using System.ComponentModel.DataAnnotations;

namespace OfficeEmpire.Data.Data.Store
{
    public class Supplier
    {
        [Key]
        public int IdSupplier { get; set; }


        [Required(ErrorMessage = "Enter supplier name")]
        [MaxLength(100, ErrorMessage = "Supplier name can be up to 100 characters")]
        [Display(Name = "Supplier Name")]
        public required string SupplierName { get; set; }


        [MaxLength(200, ErrorMessage = "Address can be up to 200 characters")]
        [Display(Name = "Address")]
        public required string Address { get; set; }


        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email")]
        public required string Email { get; set; }


        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public required string PhoneNumber { get; set; }



        [MaxLength(50, ErrorMessage = "Contact person name can be up to 50 characters")]
        [Display(Name = "Contact Person")]
        public required string ContactPerson { get; set; }


        [MaxLength(500, ErrorMessage = "Notes can be up to 500 characters")]
        [Display(Name = "Notes")]
        public string? Notes { get; set; } = string.Empty;


        //One-to-many relationship – one supplier has many products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
