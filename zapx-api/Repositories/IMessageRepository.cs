namespace ZapX.Api.Repositories
{
    public interface IMessageRepository
    {
        void Send(string message);
        uint Count(string queueName);
    }
}