using IRepositoryLayer.POCO_s.Tasking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRepositoryLayer.IRepositories.Tasking
{
    public interface ITaskingRepository
    {
        Task<IEnumerable<Tasks>> GetAllTasks();
        Task<Tasks> GetTaskById(string idTarea);
        Task<string> CreateTask(Tasks tarea);
        Task<string> UpdateTask(Tasks tarea);
        Task<int> DeleteTask(string idTarea);
        Task<int> UpdateStatus(string idTarea , int status);
        Task<IEnumerable<Tasks>> GetTasksByCategory(string idCategory);
    }
}
