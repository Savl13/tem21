using Microsoft.AspNetCore.Mvc;
using pr1_1.Data;
using pr1_1.Models;
using System.Linq;

namespace pr1_1.Controllers
{
    public class EveningMovieController : Controller
    {
        private readonly AppDbContext _context;

        public EveningMovieController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string mood)
        {
            var movies = _context.EveningMovies.AsQueryable();

            if (!string.IsNullOrEmpty(mood))
            {
                movies = movies.Where(x => x.MoodTag == mood);
                ViewBag.Mood = mood;
            }

            return View(movies.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EveningMovie movie)
        {
            if (!ModelState.IsValid)
                return View(movie);

            _context.EveningMovies.Add(movie);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var movie = _context.EveningMovies.Find(id);

            if (movie != null)
            {
                _context.EveningMovies.Remove(movie);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}