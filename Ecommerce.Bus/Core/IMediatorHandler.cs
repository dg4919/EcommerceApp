namespace Ecommerce.Bus.Core
{
    public interface IMediatorHandler
    {
        Task SendCommand<T>(T command) where T : MediatorCommand;
    }
}
