// Repositories/IBookingRepository.cs
using FindWorkerApp.Models;
using System.Collections.Generic;
namespace FindWorkerApp.Repositories
{
   

    public interface IBookingRepository
    {
        void AddBooking(Booking booking);
        Booking GetBookingById(int id);
        IEnumerable<Booking> GetBookingsByClientId(int clientId);
        IEnumerable<Booking> GetBookingsByWorkerId(int workerId);
        void UpdateBookingStatus(int bookingId, string status);
    }
}
