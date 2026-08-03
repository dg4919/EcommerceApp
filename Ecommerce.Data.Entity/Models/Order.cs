using Ecommerce.Data.Entity.Models.Common;
using Ecommerce.Data.Entity.Types;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Data.Entity.Models
{
    public class Order : FullEntity<int>
    {
        public int ProductId { get; set; }
        public required virtual Product Product { get; set; }

        public PaymentStatus PaymentStatus { get; set; }
        public PaymentType PaymentType { get; set; }
    }
}
