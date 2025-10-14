using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace FindWorkerApp.ViewModels
{
    
    public class CreateWorkerViewModel
    {
        public string Name { get; set; }
        [Required] public string Job { get; set; }
        [Required] public string Description { get; set; }
        [Required][Phone] public string PhoneNumber { get; set; }
        [Required][EmailAddress] public string Email { get; set; }
        [Required] public string Street { get; set; }
        [Required] public string City { get; set; }
        [Required] public string State { get; set; }
        [Required] public string ZipCode { get; set; }
        public List<SelectListItem> AvailableJobs { get; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "Plumber", Text = "Plumber" },
        new SelectListItem { Value = "Electrician", Text = "Electrician" },
        new SelectListItem { Value = "Carpenter", Text = "Carpenter" },
        new SelectListItem { Value = "Painter", Text = "Painter" },
        new SelectListItem { Value = "Handyman", Text = "Handyman" }
    };
    }
}
