using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using FrontEndCoreV2.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FrontEndCoreV2.Middleware.Messaging
{
    public class SendNewPost
    {
        //private readonly RequestDelegate _next;
        private readonly string _url = "amqps://tffrrikg:sN8L7RNBlRiDMq3IjrJAWl-hgxXJjaD-@goose.rmq2.cloudamqp.com/tffrrikg";
        private readonly IModel channel;
        private readonly IConnection connection;
        private readonly string replyQueueName;
        private const string QUEUE_NAME = "TwitterPostCreate";
        private readonly ConcurrentDictionary<string, TaskCompletionSource<List<postDTO>>> callbackMapper = new();

        private ConnectionFactory factory;
        private EventingBasicConsumer consumer;

        public SendNewPost()//(RequestDelegate next)
        {
            //_next = next;
            //HostName = "host.docker.internal",
            factory = new ConnectionFactory {
                //HostName = "Localhost",
                //Port = 5672,
                //UserName = "guest",
                //Password = "guest",
                Uri = new System.Uri(_url)
            };
            
            connection = factory.CreateConnection();
            channel = connection.CreateModel();
            channel.ExchangeDeclare("TwitterCloneExchange", ExchangeType.Direct, true, false, null);
            // declare a server-named queue
            
            Console.WriteLine(" [*] Waiting for messages.");
            replyQueueName = channel.QueueDeclare("FrontCreateResiver", true, false, false, null);
            channel.QueueBind(queue: replyQueueName, exchange: "TwitterCloneExchange", "TwitterPostCreateRP");
            consumer = new EventingBasicConsumer(channel);
            consumer.Received += ReciveMessage;

            channel.BasicConsume(consumer: consumer,
                                 queue: replyQueueName,
                                 autoAck: true);
            
        }

        // Test with https://localhost:5001/Privacy/?option=Hello
        //public async Task Invoke(HttpContext httpContext)
        //{
        //    var option = httpContext.Request.Query["option"];

        //    if (!string.IsNullOrWhiteSpace(option))
        //    {
        //        httpContext.Items["option"] = WebUtility.HtmlEncode(option);
        //    }

        //    await _next(httpContext);
        //}

        private async Task<List<postDTO>> CallAsync(string message, CancellationToken cancellationToken = default)
        {
            
            IBasicProperties props = channel.CreateBasicProperties();
            var correlationId = Guid.NewGuid().ToString();
            props.CorrelationId = correlationId;
            props.ReplyTo = replyQueueName;
            var messageBytes = Encoding.UTF8.GetBytes(message);
            var tcs = new TaskCompletionSource<List<postDTO>>();
            callbackMapper.TryAdd(correlationId, tcs);

            channel.BasicPublish(exchange: "TwitterCloneExchange",
                                 routingKey: QUEUE_NAME,
                                 basicProperties: props,
                                 body: messageBytes);
            
            cancellationToken.Register(() => callbackMapper.TryRemove(correlationId, out _));
            return await tcs.Task;
        }

        private void ReciveMessage(object model, BasicDeliverEventArgs ea)
        {

            Console.WriteLine(" [x] Received response");
            if (!callbackMapper.TryRemove(ea.BasicProperties.CorrelationId, out var tcs))
                return;
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            List<postDTO> post = JsonSerializer.Deserialize<List<postDTO>>(message);
            tcs.TrySetResult(post);
        }

        public async Task<List<postDTO>> TestSender(string message)
        {
            return await CallAsync(message);
        }

    }
}
