using IRepositoryLayer.IRepositories.Tasking;
using IRepositoryLayer.POCO_s;
using IRepositoryLayer.POCO_s.Tasking;
using IServiceLayer.DTOS;
using Microsoft.Data.SqlClient;
using RepoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Tasking
{
    public class TaskingRepository : BaseRepository<Tasks, SqlConnection>, ITaskingRepository
    {
        private readonly string _connectionString;
        public TaskingRepository(string connectionString) : base(connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<string> CreateTask(Tasks tarea)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var newProduct = await connection.InsertAsync<Tasks>(tarea);
                return tarea.TaskId;
            }
        }

        public async Task<int> DeleteTask(string idTarea)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var deleteTasks = await connection.DeleteAsync<Tasks>(idTarea);
                return deleteTasks;
            }
        }

        public async Task<IEnumerable<Tasks>> GetAllTasks()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var tasks = await connection.QueryAllAsync<Tasks>();
                return tasks;
            }
        }

        public async Task<Tasks> GetTaskById(string idTarea)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var task = await connection.QueryAsync<Tasks>(u => u.TaskId == idTarea);
                return task.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<Tasks>> GetTasksByCategory(string idCategory)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @$"SELECT T.TaskId, T.Title, T.Description, T.CreatedDate, T.Priority, T.Status FROM [Base de datos].[dbo].[CategoriesTasks] as CT 
                             join [Base de datos].[dbo].[Tasks] as T on  CT.TaskId = T.TaskId 
                             join [Base de datos].[dbo].[Categories] as C on CT.CategoryId = C.CategoryId 
                             where C.CategoryId = @Category";
                var tasksByCategory = await connection.ExecuteQueryAsync<Tasks>(sql, new { Category = idCategory });
                return tasksByCategory;
            }
        }

        public async Task<int> UpdateStatus(string idTarea, int status)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE [Base de datos].[dbo].[Tasks] SET [Status] = @Status WHERE [TaskId] = @IdTarea";
                int rowsAffected = await connection.ExecuteNonQueryAsync(sql, new { Status = status, IdTarea = idTarea });
                return rowsAffected;
            }
        }

        public async Task<string> UpdateTask(Tasks tarea)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var updateTask= await connection.UpdateAsync<Tasks>(tarea,
                    fields: Field.From("Title", "Description", "NameProduct"));
                var taskUpdated = await GetTaskById(tarea.TaskId);

                return taskUpdated.TaskId;
            }
        }
    }
}
