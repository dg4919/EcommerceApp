using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Bus.Core
{
    public abstract class MediatorCommand : Message
    {
        public DateTime Timestamp { get; protected set; }

        protected MediatorCommand()
        {
            Timestamp = DateTime.Now;
        }
    }
}
