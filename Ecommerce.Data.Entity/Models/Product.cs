using Ecommerce.Data.Entity.Models.Common;
using Ecommerce.Data.Entity.Types;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Data.Entity.Models
{
    public class Product : FullEntity<int>
    {
        [Required]
        public string Name { get; set; }
        public required string Description { get; set; }
        public required ProductType ProductType { get; set; }
        public required decimal Price { get; set; }
    }
}
