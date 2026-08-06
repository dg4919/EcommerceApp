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
