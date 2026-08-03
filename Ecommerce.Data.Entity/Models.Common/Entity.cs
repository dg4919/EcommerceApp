using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Entity.Models.Common
{
    public abstract class BaseEntity { }

    public abstract class Entity<T> : BaseEntity, IEntity<T> where T : struct
    {
        public virtual T Id { get; set; }
    }

    public abstract class FullEntity<T> : AuditableEntity<int>, IEntity<T> where T : struct
    {
        public virtual T Id { get; set; }
    }
}
