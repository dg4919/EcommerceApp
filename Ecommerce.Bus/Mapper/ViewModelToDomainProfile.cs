using AutoMapper;
using Ecommerce.Bus.Commands;
using Ecommerce.Infra.Dto;
using System;
using System.Collections.Generic;
using System.Text;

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
