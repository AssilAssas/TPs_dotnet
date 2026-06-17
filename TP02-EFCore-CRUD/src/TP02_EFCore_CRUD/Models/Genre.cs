using System.ComponentModel.DataAnnotations;

namespace TP02_EFCore_CRUD.Models;

public class Genre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du genre est obligatoire.")]
    [StringLength(50, MinimumLength = 2)]
    [Display(Name = "Genre")]
    public string Name { get; set; } = string.Empty;

    public List<Movie> Movies { get; set; } = new();
}
