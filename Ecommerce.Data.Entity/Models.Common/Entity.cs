using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Entity.Models.Common
{
    public abstract class Entity<T> : IEntity<T>
    {
        public virtual T Id { get; set; }
    }

    public abstract class FullEntity<T> : AuditableEntity<int>, IEntity<T>
    {
        public virtual T Id { get; set; }
    }
}
