using IRepositoryLayer.POCO_s.Tasking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRepositoryLayer.IRepositories.Tasking
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Categories>> GetAllCategories();
        Task<Categories> GetCategoryById(string idCategory);
        Task<string> CreateCategory(Categories categorie);
        Task<int> DeleteCategory(string idCategory);
    }
}
