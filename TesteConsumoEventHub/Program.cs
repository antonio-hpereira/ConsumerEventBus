using Azure.Messaging.EventHubs.Consumer;
using Azure.Messaging.EventHubs.Primitives;
using System.Text;

namespace TesteConsumoEventHub
{
    internal class Program
    {
        private const string connectionString = "Endpoint=sb://eventhack.servicebus.windows.net/;SharedAccessKeyName=hack;SharedAccessKey=HeHeVaVqyVkntO2FnjQcs2Ilh/4MUDo4y+AEhKp8z+g=;EntityPath=simulacoes";
        private const string consumerGroup = "$Default";
        private const string partitionId = "0"; // Você pode descobrir dinamicamente

        static async Task Main(string[] args)
        {
            var receiverOptions = new PartitionReceiverOptions
            {
                OwnerLevel = 200 // Epoch receiver
            };

            var receiver = new PartitionReceiver(
                consumerGroup,
                partitionId,
                EventPosition.Latest,
                connectionString,
                receiverOptions
            );

            Console.WriteLine("🎧 Escutando eventos da partição 0...");

            while (true)
            {
                var eventos = await receiver.ReceiveBatchAsync(10, TimeSpan.FromSeconds(5));

                foreach (var evento in eventos)
                {
                    var body = Encoding.UTF8.GetString(evento.EventBody.ToArray());
                    Console.WriteLine($"📨 Evento recebido:\n{body}\n");
                }
            }
        }
    }
}
