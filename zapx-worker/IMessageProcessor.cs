using System.Threading.Tasks;

namespace ZapX.Worker
{
    internal interface IMessageProcessor
    {
        internal Task ProcessMessage(string message);
    }
}