
using Domain.Entities;
namespace Infrastructure.Interfaces;

public interface IMovieService
{
    
    void Add(Movie movie);
    List<Movie> GetAll();
    Movie? GetById(int id);
    void Update(Movie movie);
    void Delete(int id);
}
