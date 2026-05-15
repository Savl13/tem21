using pr1_1.Models;
using System.Collections.Generic;

namespace pr1_1.Services
{
    public interface IEveningMovieService
    {
        List<EveningMovieViewModel> GetAll();
        List<EveningMovieViewModel> GetByGenre(string genre);
        void Add(EveningMovieViewModel movie);
    }
}