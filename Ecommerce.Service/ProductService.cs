using AutoMapper;
using Ecommerce.Bus.Commands;
using Ecommerce.Infra.CrossCutting;
using Ecommerce.Infra.Dto;
using MediatR;

namespace Ecommerce.Service
{
    public class ProductService : IProductService
    {
        public async Task<Response<int>> CreateProduct(ProductDto dto)
        {
            var command = _autoMapper.Map<CreateProductCommand>(dto);
            var result = await _mediator.Send(command);
            return Response.Get(result);
        }


        private readonly IMapper _autoMapper;
        private readonly IMediator _mediator;

        public ProductService(
            IMapper autoMapper,
            IMediator mediator)
        {
            _autoMapper = autoMapper;
            _mediator = mediator;
        }

    }
}
