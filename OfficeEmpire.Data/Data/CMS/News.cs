using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfficeEmpire.Data.Data.CMS
{
    public class News
    {
        [Key] //the following will be the primary key of the table
        public int IdNews { get; set; }


        [Required(ErrorMessage = "The title of the link is required")]
        [MaxLength(50, ErrorMessage = "The link can contain a maximum of 50 characters")]
        [Display(Name = "Link title")] //This is the name of the field visible in the interface
        public required string LinkTitle { get; set; }


        [Required(ErrorMessage = "The news title is required")]
        [MaxLength(100, ErrorMessage = "The title can contain a maximum of 100 characters")]
        [Display(Name = "News title")]
        public required string Title { get; set; }


        [Column(TypeName = "nvarchar(MAX)")] //Here I decide the type of this field in the database
        public required string Content { get; set; }


        [Display(Name = "Display position")]
        [Required(ErrorMessage = "Enter the display position")]
        public int Position { get; set; }
    }
}
