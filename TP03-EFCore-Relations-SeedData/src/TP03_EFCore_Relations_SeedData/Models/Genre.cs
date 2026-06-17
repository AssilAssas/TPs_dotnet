using System.ComponentModel.DataAnnotations;

namespace TP03_EFCore_Relations_SeedData.Models
{
    public class Genre
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string GenreName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
