using IServiceLayer.DTOS.Tasking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IServiceLayer.IServices.Tasking
{
    internal interface ITaskingService
    {

        Task<IEnumerable<TaskS>> GetAllTasks();
        Task<TaskS> GetTaskById(string idTarea);
        Task<string> CreateTask( tarea);
        Task<string> UpdateTask( tarea);
        Task<int> DeleteTask(string idTarea);
        Task<int> UpdateStatus(string idTarea, int status);
        Task<IEnumerable<TaskS>> GetTasksByCategory(string idCategory);

        Task<IEnumerable<Category>> GetAllCategories();
        Task<Category> GetCategoryById(string idCategory);
        Task<string> CreateCategory( categorie);
        Task<int> DeleteCategory(string idCategory);

    }
}
