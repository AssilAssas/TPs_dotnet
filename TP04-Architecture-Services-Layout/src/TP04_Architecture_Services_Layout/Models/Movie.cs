namespace TP04_Architecture_Services_Layout.Models;

public class Movie
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
}
