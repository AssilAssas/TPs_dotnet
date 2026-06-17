using System.ComponentModel.DataAnnotations;

namespace TP02_EFCore_CRUD.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du film est obligatoire.")]
    [StringLength(150, MinimumLength = 1)]
    [Display(Name = "Titre")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Genre")]
    public int GenreId { get; set; }

    public Genre? Genre { get; set; }
}
