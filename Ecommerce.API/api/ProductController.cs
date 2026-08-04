using Ecommerce.Infra.Dto;
using Ecommerce.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpPost]
        [Route("product/create")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
        {
            var response = await _productService.CreateProduct(productDto);
            return Ok(response);
        }

        public IProductService _productService { get; set; }
        public ProductController(
            IProductService productService)
        {
            _productService = productService;
        }
    }
}
