using DotPulsar;
using DotPulsar.Abstractions;
using DotPulsar.Extensions;
using System.Buffers;
using System.Text;
using System.Text.Json;

namespace CollegeManagementAPI.Services
{
    public class ResultSubscriber
    {
        private readonly string _pulsarUrl = "pulsar://localhost:6650";
        private readonly string _topic = "persistent://public/default/result-events";
        private readonly string _subscription = "college-management-sub";

        public async Task StartListening()
        {
            await using var client = PulsarClient.Builder()
                .ServiceUrl(new Uri(_pulsarUrl))
                .Build();

            await using var consumer = client.NewConsumer(Schema.ByteArray)
                .SubscriptionName(_subscription)
                .Topic(_topic)
                .Create();

            Console.WriteLine("College Management listening for result events...");

            await foreach (var message in consumer.Messages())
            {
                var json = System.Text.Encoding.UTF8.GetString(message.Data);
                var result = JsonSerializer.Deserialize<ResultEvent>(json);

                Console.WriteLine($"📬 Received result for StudentId: {result.StudentId}, Marks: {result.Marks}");

                await consumer.Acknowledge(message);
            }
        }
    }

    // ✅ Add this model here or import it from a shared library
    public class ResultEvent
    {
        public int StudentId { get; set; }
        public string Course { get; set; }
        public int Marks { get; set; }
    }
}
