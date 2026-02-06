using System.ComponentModel.DataAnnotations;

namespace Mission6Assignment.Models
{
    public class Form
    {
        [Key]
        public int MovieID { get; set; }
        [Required]
        public string Category1{ get; set; }
        public string? Category2 { get; set; }
        [Required]
        public string Title { get; set; }
        public int? StartYear { get; set; }
        [Required]
        public int ReleaseYear { get; set; }
        [Required]
        public string DirectorFirstName1 { get; set; }
        [Required]
        public string DirectorLastName1 { get; set; }
        public string? DirectorFirstName2 { get; set; }
        public string? DirectorLastName2 { get; set; }
        public string? Rating { get; set; }
        public bool? Edited { get; set; }
        public string? LentTo { get; set; }
        [StringLength(25)]
        public string? Notes { get; set; }
    }
}
