using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PostAccess
{
    internal class MessageReciver : IDisposable
    {
        private readonly string _url = "amqps://tffrrikg:sN8L7RNBlRiDMq3IjrJAWl-hgxXJjaD-@goose.rmq2.cloudamqp.com/tffrrikg";
        private IModel channel;

        public MessageReciver()
        {
            IConnectionFactory connectionFactory = new ConnectionFactory
            {
                //HostName = "host.docker.internal",
                //HostName = "host.docker.internal",
                //Port = 5671,
                //UserName = "guest",
                //Password = "guest",
                //HostName = "\tgoose-01.rmq2.cloudamqp.com",
                //Port = 5672,
                //UserName = "tffrrikg",
                //Password = "sN8L7RNBlRiDMq3IjrJAWl-hgxXJjaD-",
                Uri = new Uri(_url)
            };

            using IConnection connection = connectionFactory.CreateConnection();
            channel = connection.CreateModel();

            channel.ExchangeDeclare("TwitterCloneExchange", ExchangeType.Direct, true, false, null);

            channel.QueueDeclare("GetPost", true, false, false, null);
            var queueName = channel.QueueDeclare().QueueName;
            channel.QueueBind("GetPost", "TwitterCloneExchange", "TwitterPostAccess");

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += ReciveMessage;
            channel.BasicConsume("GetPost", false, consumer);

            Console.WriteLine(" [x] Awaiting RPC requests");
            Console.ReadLine();
        }


        private void ReciveMessage(object resiver, BasicDeliverEventArgs ea)
        {
            Console.WriteLine(" [x] Recived RPC request");
            List<postDTO> response = new List<postDTO>();

            byte[] body = ea.Body.ToArray();
            IBasicProperties props = ea.BasicProperties;
            IBasicProperties replyProps = channel.CreateBasicProperties();
            replyProps.CorrelationId = props.CorrelationId;

            try
            {
                var message = Encoding.UTF8.GetString(body);
                //int n = int.Parse(message);

                //RetrievePosts retrievePosts = new RetrievePosts();
                //response = retrievePosts.GetPosts();

                response.Add(new postDTO
                {
                    user = "user",
                    post_text = "post_text"
                });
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
