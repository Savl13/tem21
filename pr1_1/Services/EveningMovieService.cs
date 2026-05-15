using pr1_1.Models;
using System.Collections.Generic;
using System.Linq;

namespace pr1_1.Services
{
    public class EveningMovieService : IEveningMovieService
    {
        private static List<EveningMovieViewModel> movies = new()
        {
            new EveningMovieViewModel { Title="Interstellar", Genre="Sci-Fi", StartTime=DateTime.Now },
            new EveningMovieViewModel { Title="Titanic", Genre="Drama", StartTime=DateTime.Now }
        };

        public List<EveningMovieViewModel> GetAll()
        {
            return movies;
        }

        public List<EveningMovieViewModel> GetByGenre(string genre)
        {
            return movies.Where(x => x.Genre == genre).ToList();
        }

        public void Add(EveningMovieViewModel movie)
        {
            movies.Add(movie);
        }
    }
}