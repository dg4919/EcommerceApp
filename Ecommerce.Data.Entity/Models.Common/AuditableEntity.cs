using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Entity.Models.Common
{
    public abstract class AuditableEntity<T> : IAuditableEntity<T>
    {
        public T CreatedBy { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public T? UpdatedBy { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
