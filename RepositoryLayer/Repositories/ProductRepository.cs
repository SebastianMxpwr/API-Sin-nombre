using IRepositoryLayer.IRepositories;
using IRepositoryLayer.POCO_s;
using IServiceLayer.DTOS;
using Microsoft.Data.SqlClient;
using RepoDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories
{
    public class ProductRepository : BaseRepository<Products, SqlConnection>, IProductRepository
    {
        private readonly string _connectionString;
        public ProductRepository(string connectionString) : base(connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<string> CreateProduct(Products product)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var idProduct = await connection.InsertAsync<Products>(product);
                return idProduct.ToString();
            }
        }

        public async Task<int> DeleteProduct(string idProduct)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var deleteProduct = await connection.DeleteAsync<Products>(idProduct);
                return deleteProduct;
            }
        }

        public async Task<IEnumerable<Products>> GetAllProducts(string filters)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                if (filters.Length == 0)
                {
                    var products = await connection.QueryAllAsync<Products>();
                    return products;
                }
                else
                {
                    var filterList = filters.Split('@');
                    var filteredProducts = await connection.QueryAllAsync<Products>();
                    return filteredProducts;
                }
            }
            
        }

        public async Task<Products> GetProductById(string idProduct)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var product = await connection.QueryAsync<Products>(u => u.IdProduct == idProduct);
                return product.FirstOrDefault();
            }
        }

        public async Task<string> UpdateProduct(Products product)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var updateProduct = await connection.UpdateAsync<Products>(product,
                    fields: Field.From("Price", "PercentageDiscount", "NameProduct", "DescriptionProduct", "ArrayPathPhotos"));
                var productUpdated = await GetProductById(product.IdProduct);

                return productUpdated.IdProduct;
            }
        }
    }
}
