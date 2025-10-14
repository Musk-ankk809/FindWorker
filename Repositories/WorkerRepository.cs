

// Repositories/WorkerRepository.cs
using FindWorkerApp.Data;
using FindWorkerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FindWorkerApp.Repositories
{
    public class WorkerRepository : IWorkerRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Worker GetWorkerByUserId(int userId)
        {
            return _context.Workers.SingleOrDefault(w => w.UserId == userId);
        }

        public void AddWorker(Worker worker)
        {
            _context.Workers.Add(worker);
            _context.SaveChanges();
        }

        public Worker GetWorkerById(int id)
        {
            
            return _context.Workers
                .Include(w => w.ContactInfo)
                .Include(w => w.Address)
                .SingleOrDefault(w => w.Id == id);
        }

        public List<Worker> GetAllWorkers()
        {
            return _context.Workers
                .Include(w => w.ContactInfo) // Include the ContactInfo data
                .Include(w => w.Address) // Include the Address data
                .ToList();
        }
        public List<Worker> SearchWorkers(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return GetAllWorkers();
            }

            string term = searchTerm.ToLower();

            return _context.Workers
                .Include(w => w.Address) // Include Address data for searching
                .Include(w => w.ContactInfo) // Also include ContactInfo for consistency
                .Where(w => w.Name.ToLower().Contains(term) ||
                            w.Job.ToLower().Contains(term) ||
                            w.Address.City.ToLower().Contains(term) ||
                            w.Address.State.ToLower().Contains(term))
                .ToList();
        }

        public void UpdateWorker(Worker worker)
        {
            _context.Entry(worker).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteWorker(int id)
        {
            var worker = _context.Workers.Find(id);
            if (worker != null)
            {
                _context.Workers.Remove(worker);
                _context.SaveChanges();
            }
        }
    }
}
