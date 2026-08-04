using Ecommerce.Infra.CrossCutting;
using Ecommerce.Infra.Dto;

namespace Ecommerce.Service
{
    public interface IProductService
    {
        Task<Response<int>> CreateProduct(ProductDto dto);
    }
}
