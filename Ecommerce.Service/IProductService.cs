using Ecommerce.Service.Dto;
using Ecommerce.Service.Infra;

namespace Ecommerce.Service
{
    public interface IProductService
    {
        Task<Response<int>> CreateProduct(ProductDto dto);
    }
}
