using AutoMapper;
using Ecommerce.Bus.Commands;
using Ecommerce.Data.Entity.Models;
using Ecommerce.Data.Repository;
using MediatR;

namespace Ecommerce.Bus.Handlers
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, int>

    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _autoMapper;

        public CreateProductHandler(IProductRepository productRepository, IMapper autoMapper)
        {
            _productRepository = productRepository;
            _autoMapper = autoMapper;
        }

        public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var entity = _autoMapper.Map<Product>(request);
            await _productRepository.CreateAsync(entity);
            return entity.Id;
        }
    }
}
