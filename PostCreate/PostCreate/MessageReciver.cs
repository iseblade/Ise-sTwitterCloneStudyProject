using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PostCreate
{
    internal class MessageReciver : IDisposable
    {
        private readonly string _url = "amqps://tffrrikg:sN8L7RNBlRiDMq3IjrJAWl-hgxXJjaD-@goose.rmq2.cloudamqp.com/tffrrikg";
        private IModel channel;

        public MessageReciver()
        {
            IConnectionFactory connectionFactory = new ConnectionFactory
            {
                Uri = new Uri(_url)
            };

            using IConnection connection = connectionFactory.CreateConnection();
            channel = connection.CreateModel();

            channel.ExchangeDeclare("TwitterCloneExchange", ExchangeType.Direct, true, false, null);

            channel.QueueDeclare("CreatePost", true, false, false, null);
            var queueName = channel.QueueDeclare().QueueName;
            channel.QueueBind("CreatePost", "TwitterCloneExchange", "TwitterPostCreate");

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += ReciveMessage;
            channel.BasicConsume("CreatePost", false, consumer);

            Console.WriteLine(" [x] Awaiting RPC requests");
            Console.ReadLine();
        }


        private void ReciveMessage(object resiver, BasicDeliverEventArgs ea)
        {
            List<postDTO> response = new List<postDTO>();

            byte[] body = ea.Body.ToArray();
            IBasicProperties props = ea.BasicProperties;
            IBasicProperties replyProps = channel.CreateBasicProperties();
            replyProps.CorrelationId = props.CorrelationId;

            try
            {
                var message = Encoding.UTF8.GetString(body);
                //int n = int.Parse(message);

                //CreatePost createPost = new CreatePost();

                //response = createPost.CreatenewPost("5d0b27ce-f9ab-4357-97ed-ca3ab8466163", message);

                response.Add(new postDTO
                {
                    user = "user",
                    post_text = "post_text"
                });
                Console.WriteLine($" [.] Number resived({message})");
                //RetrievePosts retrievePosts = new RetrievePosts();
                //response = retrievePosts.RetrievalHandler(n).ToString();
            }
            catch (Exception e)
            {
                Console.WriteLine($" [.] {e.Message}");
            }
            finally
            {
                MessageSender messageSender = new MessageSender();
                messageSender.SendMessage(response, channel, ea, props, replyProps);
            }

        }

        public void Dispose()
        {
            channel.Dispose();
        }
    }
}
