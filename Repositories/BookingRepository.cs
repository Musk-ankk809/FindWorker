// Repositories/BookingRepository.cs
using FindWorkerApp.Data;
using FindWorkerApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;


namespace FindWorkerApp.Repositories
{
   
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public Booking GetBookingById(int id)
        {
            return _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.Worker)
                .Include(b => b.JobAddress)
                .SingleOrDefault(b => b.Id == id);
        }

       
        public IEnumerable<Booking> GetBookingsByClientId(int clientId)
        {
            return _context.Bookings
                .Include(b => b.Worker)
                .Include(b => b.JobAddress)
                .Where(b => b.ClientId == clientId)
                .OrderByDescending(b => b.Date)
                .ToList();
        }

       
        public IEnumerable<Booking> GetBookingsByWorkerId(int workerId)
        {
            return _context.Bookings
                .Include(b => b.Client)
                .Include(b => b.JobAddress)
                .Where(b => b.WorkerId == workerId)
                .OrderByDescending(b => b.Date)
                .ToList();
        }


        public void UpdateBookingStatus(int bookingId, string status)
        {
            var booking = _context.Bookings.Find(bookingId);
            if (booking != null)
            {
                booking.Status = status;
                _context.SaveChanges();
            }
        }
    }
}
