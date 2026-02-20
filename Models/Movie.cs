using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6Assignment.Models
{
    // represents a movie entry in the catalog.
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        [ForeignKey("CategoryId")]
        public int? CategoryId { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        [Range(1888, 2100)]
        public int? Year { get; set; }
        public string? Director { get; set; }
        public string? Rating { get; set; }
        [Required]
        public bool Edited { get; set; }
        public string? LentTo { get; set; }
        [Required]
        public bool CopiedToPlex { get; set; }
        [StringLength(25)]
        public string? Notes { get; set; }
    }
}
