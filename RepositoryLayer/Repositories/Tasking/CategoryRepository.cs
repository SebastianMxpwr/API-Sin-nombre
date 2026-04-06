using IRepositoryLayer.IRepositories.Tasking;
using IRepositoryLayer.POCO_s.Tasking;
using Microsoft.Data.SqlClient;
using RepoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Tasking
{
    public class CategoryRepository : BaseRepository<Tasks, SqlConnection>, ICategoryRepository
    {
        private readonly string _connectionString;
        public CategoryRepository(string connectionString) : base(connectionString)
        {
            _connectionString = connectionString;
        }

        public Task<string> CreateCategory(Categories categorie)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var newCategory = connection.InsertAsync<Categories>(categorie);
                return newCategory.ContinueWith(t =>categorie.CategoryId);
            }
        }

        public Task<int> DeleteCategory(string idCategory)
        {
           using (var connection = new SqlConnection(_connectionString))
            {
                var deleteCategory = connection.DeleteAsync<Categories>(idCategory);
                return deleteCategory;
            }
        }

        public Task<IEnumerable<Categories>> GetAllCategories()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var categories = connection.QueryAllAsync<Categories>();
                return categories;
            }
        }

        public async Task<Categories> GetCategoryById(string idCategory)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var categories = await connection.QueryAsync<Categories>(u => u.CategoryId == idCategory);
                return categories.FirstOrDefault();
            }
        }
    }
}
