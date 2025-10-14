using FindWorkerApp.Repositories;
using Microsoft.AspNetCore.Mvc;

using FindWorkerApp.Data;

using FindWorkerApp.Models;


namespace FindWorkerApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWorkerRepository _workerRepository;

        public HomeController(IWorkerRepository workerRepository)
        {
            _workerRepository = workerRepository;
        }

        [HttpGet]
        public IActionResult Index(string searchTerm)
        {
            IEnumerable<Worker> workers;

            if (string.IsNullOrEmpty(searchTerm))
            {
                workers = _workerRepository.GetAllWorkers();
            }
            else
            {
                workers = _workerRepository.SearchWorkers(searchTerm);
            }

            ViewBag.SearchTerm = searchTerm;
            return View(workers);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var worker = _workerRepository.GetWorkerById(id);
            if (worker == null)
            {
                return NotFound();
            }
            return View(worker);
        }
    }
}