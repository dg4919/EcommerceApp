using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Entity.Models.Common
{
    public interface IAuditableEntity<T> where T : struct
    {
        public T CreatedBy { get; set; }
        public T? UpdatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
