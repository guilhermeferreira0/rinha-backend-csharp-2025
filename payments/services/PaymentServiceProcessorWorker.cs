
namespace rinha_backend_c_.payments.services
{
    public class PaymentServiceProcessorWorker(
        MessageQueue<PaymentRequest> reqQueue,
        IServiceScopeFactory scopeFactory,
        ILogger<PaymentServiceProcessorWorker> _logger) : BackgroundService
    {
        private readonly PaymentService paymentService =
            scopeFactory.CreateScope().ServiceProvider.GetRequiredService<PaymentService>();

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            IList<Task> tasks = new List<Task>();

            for (int i = 0; i < AppConfiguration._MAX_WORKERS; i++)
            {
                tasks.Add(ProcessPaymentAsync(i, cancellationToken));
            }

            await Task.WhenAll(tasks);
        }

        private async Task ProcessPaymentAsync(int workId, CancellationToken cancellationToken)
        {
            while (await reqQueue.WaitToReadAsync(cancellationToken))
            {
                try
                {
                    var request = await reqQueue.DequeueAsync(cancellationToken);

                    await paymentService.ProcessAsync(request, cancellationToken);

                    _logger.LogInformation(
                        "Worker {WorkerId} processing item on Thread {ThreadId}",
                        workId,
                        Environment.CurrentManagedThreadId
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message, ex);
                }
                finally
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(10), cancellationToken);
                }
            }
        }
    }
}
