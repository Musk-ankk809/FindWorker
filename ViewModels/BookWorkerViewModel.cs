
// ViewModels/BookWorkerViewModel.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace FindWorkerApp.ViewModels
{
    

    public class BookWorkerViewModel
    {
        // The worker's ID to be booked
        public int WorkerId { get; set; }
        [Required]
        public string WorkerName { get; set; }

        // Booking Details
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public int DurationInHours { get; set; }

        // Job Address
        [Required]
        public string Street { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        public string ZipCode { get; set; }
    }
}
