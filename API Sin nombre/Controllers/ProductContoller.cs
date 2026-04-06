using AutoMapper;
using IServiceLayer.DTOS;
using IServiceLayer.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OperationalManagement.Models;
using OperationalManagement.ViewModels.Product;
using OperationalManagement.ViewModels.User;
using ServiceLayer.Services;

namespace API_Sin_nombre.Controllers
{
    public class ProductContoller : ApiController
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        public ProductContoller(IProductService productService, IMapper mapper) 
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet("getProductFiltered")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllUsers(string filters)
        {
            return Ok(ApiResult<List<ProductViewModel>>.Success(_mapper.Map<List<ProductViewModel>>(await _productService.GetAllProducts(filters))));

        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetProductById(string idProduct)
        {
            return Ok(ApiResult<ProductViewModel>.Success(_mapper.Map<ProductViewModel>(await _productService.GetProductById(idProduct))));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateProduct(ProductCreateViewModel product)
        {

            return Ok(ApiResult<string>.Success(await _productService.CreateProduct(_mapper.Map<Product>(product))));
        }

        [HttpPut]
        [AllowAnonymous]
        public async Task<IActionResult> UpadteProduct(ProductUpdateViewModel user)
        {

            return Ok(ApiResult<string>.Success(await _productService.UpdateProduct(_mapper.Map<Product>(user))));
        }

        [HttpDelete]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteProduct(string idProduct)
        {

            return Ok(ApiResult<int>.Success(await _productService.DeleteProduct(idProduct)));
        }
    }
}
