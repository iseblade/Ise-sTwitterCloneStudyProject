using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace ItegrationTest
{
    public class Tests
    {
        private readonly string _url = "amqps://tffrrikg:sN8L7RNBlRiDMq3IjrJAWl-hgxXJjaD-@goose.rmq2.cloudamqp.com/tffrrikg";
        private List<postDTO> response = new List<postDTO>();
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            ConnectionFactory connectionFactory = new ConnectionFactory
            {
                
                Uri = new System.Uri(_url)
            };
            using IConnection connection = connectionFactory.CreateConnection();
            IModel channel = connection.CreateModel();

            
            channel.QueueDeclare("FrontResiverTest", true, false, false, null);
            var queueName = channel.QueueDeclare().QueueName;
            channel.QueueBind("FrontResiverTest", "TwitterCloneExchange", "TwitterPostAccessTestRP");

            var consumer = new EventingBasicConsumer(channel);
            //consumer.Received += ReciveMessage;
            consumer.Received += (model, ea) =>
            {
                Console.WriteLine(" [x] Received response");
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                response = JsonSerializer.Deserialize<List<postDTO>>(message);
                if (response.Count > 0)
                {
                    Assert.Pass();
                }
                else
                {
                    Assert.Fail();
                }
            };
            channel.BasicConsume("FrontResiverTest", false, consumer);
            IBasicProperties props = channel.CreateBasicProperties();
            var correlationId = Guid.NewGuid().ToString();
            props.CorrelationId = correlationId;
            props.ReplyTo = "FrontResiverTest";

            var messageBytes = Encoding.UTF8.GetBytes("All");


            channel.ExchangeDeclare("TwitterCloneExchange", ExchangeType.Direct, true, false, null);
            channel.BasicPublish(exchange: "TwitterCloneExchange",
                                 routingKey: "TwitterPostAccess",
                                 basicProperties: props,
                                 body: messageBytes);


            //Console.WriteLine(" [x] Sent request");
            //Console.ReadLine();
            Thread.Sleep(100000);

            if (response.Count > 0)
            {
                Assert.Pass();
            }
            else
            {
                Assert.Fail();
            }
        }

        //private void ReciveMessage(object resiver, BasicDeliverEventArgs ea)
        //{
        //    Console.WriteLine(" [x] Received response");
        //    var body = ea.Body.ToArray();
        //    var message = Encoding.UTF8.GetString(body);
        //    response = JsonSerializer.Deserialize<List<postDTO>>(message);
        //    if (response.Count > 0)
        //    {
        //        Assert.Pass();
        //    }
        //    else
        //    {
        //        Assert.Fail();
        //    }

        //}
    }
}