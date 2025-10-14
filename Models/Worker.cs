using System.ComponentModel.DataAnnotations;



namespace FindWorkerApp.Models
{


    public class Worker
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Job is required.")]
        public string Job { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }
        public int ContactInfoId { get; set; }
        public ContactInfo ContactInfo { get; set; }
        public int AddressId { get; set; }
        public Address Address { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}