using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace FindWorkerApp.Models
{
   
   
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public int DurationInHours { get; set; }

        public string Status { get; set; } // e.g., "Pending", "Accepted", "Rejected"

        // Foreign Key to the client (User) who made the booking
        public int ClientId { get; set; }
        public User Client { get; set; }

        // Foreign Key to the worker who is being booked
        public int WorkerId { get; set; }
        public Worker Worker { get; set; }

        // Foreign Key to the job address
        public int JobAddressId { get; set; }
        public JobAddress JobAddress { get; set; }
    }
}
