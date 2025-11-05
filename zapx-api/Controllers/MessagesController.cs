using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using ZapX.Shared;
using System.Text;
using ZapX.Api.Repositories;

namespace ZapX.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly ILogger<MessagesController> _logger;
        private readonly IMessageRepository messageRepository;
        public MessagesController(IMessageRepository messageRepository, ILogger<MessagesController> logger)
        {
            this.messageRepository = messageRepository;
            _logger = logger;
        }

        [HttpGet]
        public string Get()
        {
            return $"Count of messages in {QueueConfig.QueueName} is {messageRepository.Count(QueueConfig.QueueName)}";
        }
        [HttpPost]
        public void Post([FromBody] string message)
        {
            _logger.LogTrace($"{nameof(MessagesController)}.{nameof(Post)} - {message}");
            messageRepository.Send(message);
        }
    }
}// TODO: extend API for user profile message routing
