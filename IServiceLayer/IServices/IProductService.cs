using IServiceLayer.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IServiceLayer.IServices
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProducts(string filters);
        Task<Product> GetProductById(string idProduct);
        Task<string> CreateProduct(Product product);
        Task<string> UpdateProduct(Product product);
        Task<int> DeleteProduct(string idProduct);

    }
}
