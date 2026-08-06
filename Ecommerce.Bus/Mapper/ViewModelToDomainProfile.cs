using AutoMapper;
using Ecommerce.Bus.Commands;
using Ecommerce.Infra.Dto;

namespace Ecommerce.Bus.Mapper
{
    public class ViewModelToDomainProfile : Profile
    {
        public ViewModelToDomainProfile()
        {
            CreateMap<ProductDto, CreateProductCommand>();
        }
    }
}
