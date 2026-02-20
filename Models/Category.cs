using System.ComponentModel.DataAnnotations;

namespace Mission6Assignment.Models
{
    // represents a movie category
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string CategoryName { get; set; }
    }
}
