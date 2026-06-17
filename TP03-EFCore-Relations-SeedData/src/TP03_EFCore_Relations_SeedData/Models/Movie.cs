using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP03_EFCore_Relations_SeedData.Models
{
    public class Movie
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Movie name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Release date is required.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Movie Added")]
        public DateTime MovieAdded { get; set; } = DateTime.Now;

        [Display(Name = "Photo")]
        public string? PhotoPath { get; set; }

        // Foreign Key to Genre
        [Required(ErrorMessage = "Genre is required.")]
        [Display(Name = "Genre")]
        public Guid GenreId { get; set; }

        [ForeignKey("GenreId")]
        public Genre? Genre { get; set; }

        // Optional: Customer who rented the movie
        public Guid? CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }
    }
}
