using AutoMapper;
using Ecommerce.Bus.Commands;
using Ecommerce.Data.Entity.Models;
using Ecommerce.Infra.Dto;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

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
