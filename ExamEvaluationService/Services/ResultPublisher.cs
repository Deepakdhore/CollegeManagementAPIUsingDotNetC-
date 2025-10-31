namespace ExamEvaluationService.Services
{
    using DotPulsar;
    using DotPulsar.Abstractions;
    using DotPulsar.Extensions;
    using ExamEvaluationService.Dto;
    using ExamEvaluationService.Models;
    using System.Buffers;
    using System.Text.Json;

    public class ResultPublisher
    {
        private readonly IPulsarClient _client;
        private readonly IProducer<ReadOnlySequence<byte>> _producer;

        public ResultPublisher()
        {
            _client = PulsarClient.Builder()
                .ServiceUrl(new Uri("pulsar://localhost:6650"))
                .Build();

            _producer = _client.NewProducer()
                .Topic("persistent://public/default/result-events")
                .Create();
        }


        public async Task<ResultEvent> PublishResult(ResultEvent result)
        {
            var message = JsonSerializer.SerializeToUtf8Bytes(result);
            await _producer.Send(new ReadOnlySequence<byte>(message));
            Console.WriteLine($"✅ Published result for StudentId {result.StudentId}");
            return result;
        }


    }
}
