// Controllers/BookingController.cs
using FindWorkerApp.Models;
using FindWorkerApp.Repositories;
using FindWorkerApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FindWorkerApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly IWorkerRepository _workerRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;

        public BookingController(IWorkerRepository workerRepository, IUserRepository userRepository, IBookingRepository bookingRepository)
        {
            _workerRepository = workerRepository;
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
        }

        // Client-side: Book a worker
        [Authorize(Roles = "Client")]
        [HttpGet]
        public IActionResult Book(int workerId)
        {
            var worker = _workerRepository.GetWorkerById(workerId);
            if (worker == null) { return NotFound(); }
            var model = new BookWorkerViewModel { WorkerId = worker.Id, WorkerName = worker.Name };
            return View(model);
        }

        [Authorize(Roles = "Client")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Book(BookWorkerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var clientId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var jobAddress = new JobAddress { Street = model.Street, City = model.City, State = model.State, ZipCode = model.ZipCode };
                var booking = new Booking { ClientId = clientId, WorkerId = model.WorkerId, Date = model.Date, DurationInHours = model.DurationInHours, Status = "Pending", JobAddress = jobAddress };
                _bookingRepository.AddBooking(booking);
                return RedirectToAction("MyBookings");
            }
            return View(model);
        }

        // Client-side: View my booking requests
        [Authorize(Roles = "Client")]
        [HttpGet]
        public IActionResult MyBookings()
        {
            var clientId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var myBookings = _bookingRepository.GetBookingsByClientId(clientId);
            return View(myBookings);
        }

        // Worker-side: View incoming booking requests
        [Authorize(Roles = "Worker")]
        [HttpGet]
        public IActionResult MyRequests()
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var worker = _workerRepository.GetWorkerByUserId(currentUserId);
            // Added check to redirect if a worker doesn't have a profile yet
            if (worker == null) { return RedirectToAction("Create", "Worker"); }
            var myRequests = _bookingRepository.GetBookingsByWorkerId(worker.Id);
            return View(myRequests);
        }

        // Worker-side: Accept a booking request
        [Authorize(Roles = "Worker")]
        [HttpPost]
        [ValidateAntiForgeryToken] // Added validation
        public IActionResult AcceptRequest(int id)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var booking = _bookingRepository.GetBookingById(id);
            // Added a security check to ensure the booking belongs to this worker
            if (booking == null || booking.Worker.UserId != currentUserId) { return Forbid(); }

            _bookingRepository.UpdateBookingStatus(id, "Accepted");
            return RedirectToAction("MyRequests");
        }

        // Worker-side: Reject a booking request
        [Authorize(Roles = "Worker")]
        [HttpPost]
        [ValidateAntiForgeryToken] // Added validation
        public IActionResult RejectRequest(int id)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var booking = _bookingRepository.GetBookingById(id);
            // Added a security check to ensure the booking belongs to this worker
            if (booking == null || booking.Worker.UserId != currentUserId) { return Forbid(); }

            _bookingRepository.UpdateBookingStatus(id, "Rejected");
            return RedirectToAction("MyRequests");
        }
    }
}