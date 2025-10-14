using FindWorkerApp.Data;
using FindWorkerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FindWorkerApp.Repositories
{



    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context) { _context = context; }
        public User GetUserById(int id) { return _context.Users.Find(id); }
        public User GetUserByUsername(string username) { return _context.Users.SingleOrDefault(u => u.Username == username); }
        public void AddUser(User user) { _context.Users.Add(user); _context.SaveChanges(); }
        public List<User> GetAllUsers() { return _context.Users.ToList(); }
        public void UpdateUserRole(int userId, string newRole)
        {
            var user = _context.Users.Find(userId);
            if (user != null) { user.Role = newRole; _context.SaveChanges(); }
        }
    public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }

        public void UpdateUser(User user)
        {
            _context.Entry(user).State = EntityState.Modified;
            _context.SaveChanges();
        }
    }
}
