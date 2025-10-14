using FindWorkerApp.Models;
using FindWorkerApp.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using FindWorkerApp.ViewModels;


namespace FindWorkerApp.Controllers
{
   
    [Authorize]
    public class WorkerController : Controller
    {
        private readonly IWorkerRepository _workerRepository;
        private readonly IUserRepository _userRepository;

        public WorkerController(IWorkerRepository workerRepository, IUserRepository userRepository)
        {
            _workerRepository = workerRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!User.IsInRole("Worker"))
            {
                return RedirectToAction("Index", "Home");
            }

            var model = new CreateWorkerViewModel();
            if (TempData.ContainsKey("Username"))
            {
                model.Name = TempData["Username"].ToString();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateWorkerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var contactInfo = new ContactInfo { PhoneNumber = model.PhoneNumber, Email = model.Email };
                var address = new Address { Street = model.Street, City = model.City, State = model.State, ZipCode = model.ZipCode };
                var worker = new Worker { Name = model.Name, Job = model.Job, Description = model.Description, UserId = userId, ContactInfo = contactInfo, Address = address };
                _workerRepository.AddWorker(worker);
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }
        [Authorize]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var worker = _workerRepository.GetWorkerById(id);
            if (worker == null) { return NotFound(); }
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (worker.UserId != currentUserId && !User.IsInRole("Admin")) { return Forbid(); }

            var model = new CreateWorkerViewModel
            {
                Name = worker.Name,
                Job = worker.Job,
                Description = worker.Description,
                PhoneNumber = worker.ContactInfo?.PhoneNumber,
                Email = worker.ContactInfo?.Email,
                Street = worker.Address?.Street,
                City = worker.Address?.City,
                State = worker.Address?.State,
                ZipCode = worker.Address?.ZipCode
            };

            // Set the selected item for the dropdown
            model.AvailableJobs.ForEach(item =>
            {
                if (item.Value == model.Job)
                {
                    item.Selected = true;
                }
            });

            ViewBag.WorkerId = id;
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CreateWorkerViewModel model)
        {
            var worker = _workerRepository.GetWorkerById(id);
            if (worker == null)
            {
                return NotFound();
            }

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (worker.UserId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                model.AvailableJobs.ForEach(item =>
                {
                    if (item.Value == model.Job)
                    {
                        item.Selected = true;
                    }
                });
                ViewBag.WorkerId = id;
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.WorkerId = id;
                return View(model);
            }

            worker.Name = model.Name;
            worker.Job = model.Job;
            worker.Description = model.Description;
            if (worker.ContactInfo == null)
            {
                worker.ContactInfo = new ContactInfo();
            }
            worker.ContactInfo.PhoneNumber = model.PhoneNumber;
            worker.ContactInfo.Email = model.Email;
            if (worker.Address == null)
            {
                worker.Address = new Address();
            }
            worker.Address.Street = model.Street;
            worker.Address.City = model.City;
            worker.Address.State = model.State;
            worker.Address.ZipCode = model.ZipCode;

            _workerRepository.UpdateWorker(worker);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var worker = _workerRepository.GetWorkerById(id);
            if (worker == null)
            {
                return NotFound();
            }

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (worker.UserId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return View(worker);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var worker = _workerRepository.GetWorkerById(id);
            if (worker == null)
            {
                return NotFound();
            }

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (worker.UserId != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            _workerRepository.DeleteWorker(id);

            return RedirectToAction("Index", "Home");
        }
    }
}
