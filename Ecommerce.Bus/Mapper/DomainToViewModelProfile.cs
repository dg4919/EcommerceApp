using AutoMapper;
using Ecommerce.Bus.Commands;
using Ecommerce.Data.Entity.Models;

namespace Ecommerce.Bus.Mapper
{
    public class DomainToViewModelProfile : Profile
    {
        public DomainToViewModelProfile()
        {
            CreateMap<CreateProductCommand, Product>();
        }
    }
}
