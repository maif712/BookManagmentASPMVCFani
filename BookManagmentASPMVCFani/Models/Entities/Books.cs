using System.ComponentModel.DataAnnotations;

namespace BookManagmentASPMVCFani.Models.Entities
{
    public class Books
    {
        [Key]
        public string Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public double Price { get; set; }

        [Required]
        public double Rating { get; set; }

        [Required]
        public string Category { get; set; }
        [Required]
        public int PageNumber { get; set; }

        [Required]
        public int PublishYear { get; set; }

    }
}
