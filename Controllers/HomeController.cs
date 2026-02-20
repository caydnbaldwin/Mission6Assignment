using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6Assignment.Models;

namespace Mission6Assignment.Controllers
{
    public class HomeController : Controller
    {
        private MovieFormContext _context;

        public HomeController(MovieFormContext temp)
        {
            _context = temp;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MovieList()
        {
            // grab all movies
            ViewBag.Movies = _context.Movies
                .OrderBy(movie => movie.Title)
                .ToList();

            return View();
        }

        public IActionResult GetToKnowJoel()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MovieForm()
        {
            // grab all categories
            ViewBag.Categories = _context.Categories
                .OrderBy(category => category.CategoryName)
                .ToList();

            return View(new Movie());
        }

        [HttpPost]
        public IActionResult MovieForm(Movie response)
        {
            // verify valid form input
            if (ModelState.IsValid)
            {
                // add form to db
                _context.Movies.Add(response);
                _context.SaveChanges();

                return View("Confirmation", response);
            }
            else
            {
                // grab all categories
                ViewBag.Categories = _context.Categories
                    .OrderBy(category => category.CategoryName)
                    .ToList();

                return View(response);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            // grab specific movie to edit
            Movie movieToEdit = _context.Movies
                .Single(movie => movie.MovieId == id);

            // grab all categories
            ViewBag.Categories = _context.Categories
                .OrderBy(category => category.CategoryName)
                .ToList();

            return View("MovieForm", movieToEdit);
        }

        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            // update movie in db
            _context.Update(movie);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            // grab specific movie to delete
            Movie movieToDelete = _context.Movies
                .Single(movie => movie.MovieId == id);

            return View(movieToDelete);
        }

        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            // delete movie from db
            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }
    }
}
