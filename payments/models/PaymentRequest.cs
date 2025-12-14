namespace rinha_backend_c_.payments.models
{
    public record PaymentRequest
    {
        public Guid correlationId { get; init; }
        public decimal amount { get; init; }

        public PaymentRequest(Guid correlationId, decimal amount)
        {
            this.correlationId = correlationId;
            this.amount = amount;
        }
    }
}
