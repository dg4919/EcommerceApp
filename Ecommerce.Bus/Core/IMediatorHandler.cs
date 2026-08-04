using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Bus.Core
{
    public interface IMediatorHandler
    {
        Task SendCommand<T>(T command) where T : MediatorCommand;
    }
}
