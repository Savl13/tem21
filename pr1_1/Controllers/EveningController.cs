using Microsoft.AspNetCore.Mvc;
using pr1_1.Models;
using System.Collections.Generic;
using System.Linq;

namespace pr1_1.Controllers
{
    public class EveningController : Controller
    {
        private static List<Movie> movies = new List<Movie>()
        {
            new Movie
            {
                Title = "Interstellar",
                Genre = "Sci-Fi",
                RecommendedBy = "Alex"
            },

            new Movie
            {
                Title = "Titanic",
                Genre = "Drama",
                RecommendedBy = "Kate"
            },

            new Movie
            {
                Title = "John Wick",
                Genre = "Action",
                RecommendedBy = "Mike"
            },

            new Movie
            {
                Title = "The Hangover",
                Genre = "Comedy",
                RecommendedBy = "Alex"
            }
        };

        public IActionResult Index()
        {
            return View(movies);
        }

        [Route("Evening/ByFriend/{name}")]
        public IActionResult ByFriend(string name)
        {
            var result = movies
                .Where(x => x.RecommendedBy.ToLower() == name.ToLower())
                .ToList();

            ViewBag.Friend = name;

            return View(result);
        }

        [HttpPost]
        public IActionResult ByGenre(string genre)
        {
            var result = movies
                .Where(x => x.Genre == genre)
                .ToList();

            ViewBag.Genre = genre;

            return View(result);
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            movies.Add(movie);

            return RedirectToAction("Index");
        }
    }
}