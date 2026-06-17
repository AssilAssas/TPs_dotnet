using TP04_Architecture_Services_Layout.Models;

namespace TP04_Architecture_Services_Layout.Services.ServiceContracts;

public interface IMovieService
{
    List<Movie> GetAllMovies();
    List<Movie> GetAllMoviesOrderedByName();
    List<Movie> GetMoviesByGenreId(int genreId);
    List<Movie> GetMoviesByGenreName(string genreName);
    Movie? GetMovieById(int id);
}
