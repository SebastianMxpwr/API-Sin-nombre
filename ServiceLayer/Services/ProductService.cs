using AutoMapper;
using IRepositoryLayer.IRepositories;
using IRepositoryLayer.POCO_s;
using IServiceLayer.DTOS;
using IServiceLayer.IServices;
using Microsoft.Extensions.Configuration;
using OperationalManagement.Logger;
using ServiceLayer.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _loggerManager;


        public ProductService(IProductRepository productRepository, 
            IMapper mapper,
            IConfiguration configuration, ILoggerManager loggerManager) 
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _configuration = configuration;
            _loggerManager = loggerManager;
        }

        public async Task<string> CreateProduct(Product product)
        {
            try
            {

                product.IdProduct = Guid.NewGuid().ToString();
                var mappedProduct = _mapper.Map<Products>(product);
                var result = await _productRepository.CreateProduct(mappedProduct);
                return result;
            }
            catch (Exception ex)
            {

                _loggerManager.LogError($"Error trying to create a new product : {ex.Message}", ex);
                throw new BadRequestException($"Error trying to create a new product : {ex.Message}");
            }
        }

        public async Task<int> DeleteProduct(string idProduct)
        {
            try
            {
                var deleteResult = await _productRepository.DeleteProduct(idProduct);
                return deleteResult;
            }
            catch (Exception ex)
            {

                _loggerManager.LogError($"Error at deleting this product --> {idProduct} : {ex.Message}", ex);
                throw new BadRequestException($"Error at deleting this product --> {idProduct} : {ex.Message}");
            }
        }

        public async Task<List<Product>> GetAllProducts(string filters)
        {
            try
            {
                var allProductsFiltered = await _productRepository.GetAllProducts(filters);
                var map = _mapper.Map<List<Product>>(allProductsFiltered);
                return map;
            }
            catch (Exception ex)
            {

                _loggerManager.LogError($"Error getting all the products : {ex.Message}", ex);
                throw new BadRequestException($"Error getting all the products : {ex.Message}");
            }
        }

        public async Task<Product> GetProductById(string idProduct)
        {
            try
            {
                var product = await _productRepository.GetProductById(idProduct);
                var map = _mapper.Map<Product>(product);
                return map;
            }
            catch (Exception ex)
            {

                _loggerManager.LogError($"Error getting all the products : {ex.Message}", ex);
                throw new BadRequestException($"Error getting all the products : {ex.Message}");
            }
        }

        public async Task<string> UpdateProduct(Product product)
        {
            try
            {
                var mappedProduct = _mapper.Map<Products>(product);
                var result = await _productRepository.UpdateProduct(mappedProduct);
                return result;
            }
            catch (Exception ex)
            {

                _loggerManager.LogError($"Error trying to update a this product --> {product.IdProduct} : {ex.Message}", ex);
                throw new BadRequestException($"Error trying to update a this product --> {product.IdProduct}");
            }
        }
    }
}
