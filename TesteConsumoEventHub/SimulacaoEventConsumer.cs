using Azure.Messaging.EventHubs.Consumer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TesteConsumoEventHub
{
    public class SimulacaoEventConsumer
    {
        private const string connectionString = "Endpoint=sb://eventhack.servicebus.windows.net/;SharedAccessKeyName=hack;SharedAccessKey=HeHeVaVqyVkntO2FnjQcs2Ilh/4MUDo4y+AEhKp8z+g=;EntityPath=simulacoes";
        private const string consumerGroup = EventHubConsumerClient.DefaultConsumerGroupName;

        public async Task IniciarConsumoAsync()
        {
            await using var consumer = new EventHubConsumerClient(consumerGroup, connectionString);

            Console.WriteLine("🔄 Aguardando eventos...");

            await foreach (PartitionEvent evento in consumer.ReadEventsAsync())
            {
                try
                {
                    var json = Encoding.UTF8.GetString(evento.Data.EventBody.ToArray());
                    //var simulacao = JsonSerializer.Deserialize<ResultadoFinalSimulacaoViewModel>(json);
                    Console.WriteLine($"✅ Simulação recebida: Produto {json}");
                    //Console.WriteLine($"✅ Simulação recebida: Produto {simulacao.CO_PRODUTO}, Juros {simulacao.VR_TAXA_JUROS}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erro ao processar evento: {ex.Message}");
                }
            }
        }
    }

    public class ResultadoFinalSimulacaoViewModel
    {
        [JsonPropertyName("idsimulacao")]
        public Guid CO_SIMULACAO_FINAL { get; set; }

        [JsonPropertyName("codigoProduto")]
        public int CO_PRODUTO { get; set; }

        [JsonPropertyName("descricaoProduto")]
        public string NO_DESCRICAO_PRODUTO { get; set; }

        [JsonPropertyName("taxaJuros")]
        public decimal VR_TAXA_JUROS { get; set; }

        [JsonPropertyName("simulacao_sac")]
        public List<TipoParcelasViewModel> SIMULACAO_SAC { get; set; }


    }

    public class TipoParcelasViewModel
    {
        public string TipoParcela { get; set; }
        public List<ResultadoSimulacaoViewModel> Parcelas { get; set; }
    }
    public class ResultadoSimulacaoViewModel
    {
        [JsonPropertyName("parcela")]
        public int NU_NUMERO_PARCELAS { get; set; }

        [JsonPropertyName("valorAmortizado")]
        [JsonConverter(typeof(Decimal2CasasConverter))]
        public decimal VR_VALOR_AMORTIZADO { get; set; }
        [JsonPropertyName("valorJuros")]
        public decimal VR_VALOR_JUROS { get; set; }

        [JsonPropertyName("valorParcela")]
        public decimal VR_VALOR_PARCELAS { get; set; }

        [JsonPropertyName("saldoDevedor")]
        public decimal VR_SALDO_DEVEDOR { get; set; }


    }

    public class Decimal2CasasConverter : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.GetDecimal();

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        => writer.WriteNumberValue(Math.Round(value, 2));
}

}
