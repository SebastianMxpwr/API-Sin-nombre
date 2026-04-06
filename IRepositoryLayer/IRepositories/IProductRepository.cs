using IRepositoryLayer.POCO_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRepositoryLayer.IRepositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Products>> GetAllProducts(string filters);
         Task<Products> GetProductById(string idProduct);
         Task<string> CreateProduct(Products product);
         Task<string> UpdateProduct(Products product);
         Task<int> DeleteProduct(string idProduct);
    }
}
