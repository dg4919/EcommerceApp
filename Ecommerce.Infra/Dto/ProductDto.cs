using Ecommerce.Data.Entity.Types;

namespace Ecommerce.Infra.Dto
{
    public class ProductDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ProductType ProductType { get; set; }
        public decimal Price { get; set; }
    }
}
