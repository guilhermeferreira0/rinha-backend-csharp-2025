using System.Net;

namespace rinha_backend_c_.payments.clients
{
    public class PaymentClient(
        IHttpClientFactory httpClientFactory,
        ILogger<PaymentClient> _logger
        )
    {
        public async Task<HttpResponseMessage> PaymentAsync(
            Payment payment,
            CancellationToken cancellationToken = default
            )
        {
            HttpClient client = httpClientFactory.CreateClient(payment.gateway.ToString());

            try
            {
                //var result = await client.PostAsJsonAsync(
                //    "/payments",
                //    payment,
                //    ConfigJsonSerializerContext.Default.Payment,
                //    cancellationToken
                //    );

                return new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex);
                return new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.InternalServerError
                };
            }
            finally
            {
                client.Dispose();
            }
        }

    }
}
