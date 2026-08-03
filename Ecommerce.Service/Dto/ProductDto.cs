using Ecommerce.Data.Entity.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Service.Dto
{
    public class ProductDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ProductType ProductType { get; set; }
        public decimal Price { get; set; }
    }
}
