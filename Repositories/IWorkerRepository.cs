using FindWorkerApp.Models;


namespace FindWorkerApp.Repositories
{

    
    public interface IWorkerRepository
    {
        void AddWorker(Worker worker);
        Worker GetWorkerById(int id);
        List<Worker> GetAllWorkers();
        List<Worker> SearchWorkers(string searchTerm);
        void UpdateWorker(Worker worker);
        void DeleteWorker(int id);
        Worker GetWorkerByUserId(int userId);
    }
}
