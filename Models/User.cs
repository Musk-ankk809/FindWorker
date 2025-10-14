using System.ComponentModel.DataAnnotations;

namespace FindWorkerApp.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; }


        [Required(ErrorMessage = "Password is required.")]
        public string PasswordHash { get; set; }

        public string Role { get; set; }
    }
}