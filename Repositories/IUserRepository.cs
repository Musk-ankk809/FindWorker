
using FindWorkerApp.Models;

namespace FindWorkerApp.Repositories
{
    public interface IUserRepository
    {
        User GetUserById(int id);
        User GetUserByUsername(string username);
        void AddUser(User user);
        List<User> GetAllUsers();
        void UpdateUserRole(int userId, string newRole);
        void DeleteUser(int id);
        void UpdateUser(User user);

    }
}
