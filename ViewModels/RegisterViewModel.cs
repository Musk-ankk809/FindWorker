using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
namespace FindWorkerApp.ViewModels
{
    
    public class RegisterViewModel
    {
        [Required][StringLength(50, MinimumLength = 3)] public string Username { get; set; }
        [Required][DataType(DataType.Password)] public string Password { get; set; }
        [Required][DataType(DataType.Password)][Compare("Password")] public string ConfirmPassword { get; set; }
        [Required] public string Role { get; set; }
        public List<string> Roles { get; set; } = new List<string> { "Client", "Worker" };
    }
}
