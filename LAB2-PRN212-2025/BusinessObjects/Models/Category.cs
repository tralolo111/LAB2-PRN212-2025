using System.ComponentModel.DataAnnotations;

namespace BusinessObjects.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;
    }
}
