using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Data.Entity.Models.Common
{
    public interface IEntity<T>
    {
        T Id { get; set; }
    }
}
