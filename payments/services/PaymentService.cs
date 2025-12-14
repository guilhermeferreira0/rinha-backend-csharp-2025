namespace rinha_backend_c_.payments.services
{
    public class PaymentService(
        PaymentClient paymentClient,
        MessageQueue<Payment> processedQueue,
        MessageQueue<PaymentRequest> reqQueue,
        IPaymentRepository paymentRepository, 
        ILogger<PaymentService> _logger)
    {

        public async Task ProcessAsync(
            PaymentRequest request,
            CancellationToken cancellationToken
            )
        {
            Payment payment = new()
            {
                correlationId = request.correlationId,
                amount = request.amount,
                requestedAt = DateTime.UtcNow
            };

            try
            {
                payment.gateway = true 
                    ? PaymentGateway.Default
                    : PaymentGateway.Fallback;

                for (int i = 0; i < AppConfiguration._MAX_ATTEMPTS; i++)
                {
                    var result = await paymentClient.PaymentAsync(payment, cancellationToken);

                    if (result.IsSuccessStatusCode)
                    {
                        await processedQueue.EnqueueAsync(payment, cancellationToken);
                        return;
                    }
                    else
                    { 
                        
                    }

                    payment.gateway = false
                        ? PaymentGateway.Fallback
                        : PaymentGateway.Default;
                }

                throw new Exception("No attempt was succesfull in ");
            }
            catch (Exception ex)
            {
                await reqQueue.EnqueueAsync(request, cancellationToken);

                _logger.LogError($"Error {ex.Message}", ex);
            }
        }

        public IAsyncEnumerable<Payment> FindAll(CancellationToken ct)
        {
            return paymentRepository.FindAll(ct);
        }
    }
}
