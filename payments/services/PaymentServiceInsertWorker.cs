
namespace rinha_backend_c_.payments.services
{
    public sealed class PaymentServiceInsertWorker(
        MessageQueue<Payment> processedQueue,
        IServiceScopeFactory scopeFactory,
        ILogger<PaymentServiceInsertWorker> _logger) : BackgroundService
    {

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (await processedQueue.WaitToReadAsync(cancellationToken))
            {
                try
                {
                    if (processedQueue.Count >= AppConfiguration._MAX_ATTEMPTS)
                    {
                        IEnumerable<Payment> payments = await processedQueue.ReadAllAsync(cancellationToken);

                        using var scope = scopeFactory.CreateScope();
                        var paymentRepository =
                            scope.ServiceProvider.GetRequiredService<IPaymentRepository>();

                        _logger.LogInformation("Saving payments on database");
                        await paymentRepository.Save(payments);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message, ex);
                }

                await Task.Delay(TimeSpan.FromMilliseconds(600), cancellationToken);
            }

        }
    }
}
