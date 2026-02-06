using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcSegundaPracticaPGS.Models;
using MvcSegundaPracticaPGS.Repositories;

namespace MvcSegundaPracticaPGS.Controllers
{
    public class ComicsController : Controller
    {
        private RepositoryComics repo;
        public ComicsController()
        {
            this.repo = new RepositoryComics();
        }
        
        public IActionResult Index()
        {
            List<Comic> comics = this.repo.GetComics();
            return View(comics);
        }

        //Create
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Comic com)
        {
            this.repo.CreateComic(com);
            return RedirectToAction("Index");
        }

        //DETALLES
        public IActionResult Details(int id)
        {
            Comic com = this.repo.GetComic(id);
            return View(com);
        }
    }
}
