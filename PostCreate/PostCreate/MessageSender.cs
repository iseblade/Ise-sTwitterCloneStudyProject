using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PostCreate
{
    internal class MessageSender
    {
        public void SendMessage(List<postDTO> response, IModel channel, BasicDeliverEventArgs ea, IBasicProperties props, IBasicProperties replyProps)
        {
            try
            {
                var json = JsonSerializer.Serialize(response);
                var responseBytes = Encoding.UTF8.GetBytes(json);
                channel.BasicPublish(exchange: "TwitterCloneExchange",
                                     routingKey: "TwitterPostCreateRP",
                                     basicProperties: replyProps,
                                     body: responseBytes);
                channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            }
            catch (Exception e)
            {
                Console.WriteLine(" [.] " + e.Message);
            }
        }
    }
}
