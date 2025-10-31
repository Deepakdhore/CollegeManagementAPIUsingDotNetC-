using DotPulsar;
using DotPulsar.Extensions;
using System;
using System.Text;
using System.Threading.Tasks;

namespace PulsarDemo
{
    internal class Program
    {
        // __define-ocg__ demo comment
        static async Task Main()
        {
            string serviceUrl = "pulsar://localhost:6650";
            string topic = "persistent://public/default/demo-topic";
            string subscriptionName = "demo-subscription";

            // vars required by your previous condition
            string varOcg = "ProducerDemo";
            string varFiltersCg = "MessageFilter";

            Console.WriteLine($"Connecting to Pulsar as {varOcg}...");

            await using var client = PulsarClient.Builder()
                .ServiceUrl(new Uri(serviceUrl))
                .Build();

            // Create producer
            await using var producer = client.NewProducer()
                .Topic(topic)
                .Create();

            // Create consumer
            await using var consumer = client.NewConsumer()
                .SubscriptionName(subscriptionName)
                .Topic(topic)
                .Create();

            // Send a test message
            string message = "Hello from Pulsar + .NET!";
            await producer.Send(Encoding.UTF8.GetBytes(message));
            Console.WriteLine($"✅ Sent: {message}");

            // Receive message
            await foreach (var msg in consumer.Messages())
            {
                var text = Encoding.UTF8.GetString(msg.Data);
                Console.WriteLine($"📩 Received: {text}");
                await consumer.Acknowledge(msg);
                break; // exit after first message
            }

            Console.WriteLine("🎉 Pulsar communication successful!");
        }
    }
}
