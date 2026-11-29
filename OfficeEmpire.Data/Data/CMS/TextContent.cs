using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OfficeEmpire.Data.Data.CMS
{
    public class TextContent
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a unique key")]
        [MaxLength(100)]
        public required string Key { get; set; }

        [Required(ErrorMessage = "Please enter the content")]
        [Column(TypeName = "nvarchar(MAX)")]
        public required string Value { get; set; }
    }
}
