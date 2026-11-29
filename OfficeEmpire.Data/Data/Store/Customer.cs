using System.ComponentModel.DataAnnotations;


namespace OfficeEmpire.Data.Data.Store
{
    public class Customer
    {
        [Key]
        public int IdCustomer { get; set; }


        [Required(ErrorMessage = "Enter customer's first name")]
        [MaxLength(50, ErrorMessage = "First name can be up to 50 characters")]
        [Display(Name = "First Name")]
        public required string FirstName { get; set; }


        [Required(ErrorMessage = "Enter customer's last name")]
        [MaxLength(50, ErrorMessage = "Last name can be up to 50 characters")]
        [Display(Name = "Last Name")]
        public required string LastName { get; set; }


        [Required(ErrorMessage = "Enter customer's email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email")]
        public required string Email { get; set; }


        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public required string PhoneNumber { get; set; }


        [MaxLength(200, ErrorMessage = "Address can be up to 200 characters")]
        [Display(Name = "Address")]
        public required string Address { get; set; }


        [MaxLength(500, ErrorMessage = "Notes can be up to 500 characters")]
        [Display(Name = "Notes")]
        public string? Notes { get; set; } = string.Empty;
    }
}
