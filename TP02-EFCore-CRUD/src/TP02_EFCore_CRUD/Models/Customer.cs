using System.ComponentModel.DataAnnotations;

namespace TP02_EFCore_CRUD.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du client est obligatoire.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;
}
