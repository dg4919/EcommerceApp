using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Entity.Models.Common
{
    public abstract class AuditableEntity<T> : BaseEntity, IAuditableEntity<T> where T : struct
    {
        public T CreatedBy { get; set; }
        public T? UpdatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
    }
}
