using TP01_ASPNet_MVC_Routage.Models;

namespace TP01_ASPNet_MVC_Routage.ViewModels;

public class CustomerMoviesViewModel
{
    public Customer Customer { get; set; } = new();
    public List<Movie> Movies { get; set; } = new();
}
