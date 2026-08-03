using AutoMapper;
using Ecommerce.Service.Dto;
using Ecommerce.Service.Infra;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Service
{
    internal class ProductService : IProductService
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
