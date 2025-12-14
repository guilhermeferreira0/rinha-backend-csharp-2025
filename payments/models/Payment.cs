using System.Text.Json.Serialization;

namespace rinha_backend_c_.payments.models
{
    public class Payment
    {
        public Guid correlationId { get; set; }
        public decimal amount { get; set; }
        public DateTime requestedAt { get; set; }

        [JsonIgnore]
        public PaymentGateway gateway { get; set; }
    }
}
