using Ecommerce.Data.Entity.Types;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Bus.Commands
{
    public class CreateProductCommand : IRequest<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ProductType ProductType { get; set; }
        public decimal Price { get; set; }
    }
}
