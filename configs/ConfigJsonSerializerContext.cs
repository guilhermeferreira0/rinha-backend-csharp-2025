using System.Text.Json.Serialization;

namespace rinha_backend_c_.configs
{
    [JsonSerializable(typeof(PaymentRequest))]
    [JsonSerializable(typeof(DateTimeOffset?))]
    [JsonSerializable(typeof(Payment))]
    [JsonSerializable(typeof(PaymentGateway))]
    public sealed partial class ConfigJsonSerializerContext : JsonSerializerContext;
}
