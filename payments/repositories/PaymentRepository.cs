
using System.Runtime.CompilerServices;

namespace rinha_backend_c_.payments.repository
{
    public sealed class PaymentRepository(
        MessageQueue<Payment> processedQueue,
        NpgsqlDataSource dbSource) : IPaymentRepository
    {

        private static Payment ReaderBuilderPayment(NpgsqlDataReader reader)
        {
            return new Payment
            {
                correlationId = reader.GetGuid(reader.GetOrdinal("correlationId")),
                amount = (decimal)reader.GetDouble(reader.GetOrdinal("amount")),
                requestedAt = reader.GetDateTime(reader.GetOrdinal("requestedAt")),
                gateway = (PaymentGateway)reader.GetInt16(reader.GetOrdinal("gateway"))
            };
        }

        public async Task Save(
            IEnumerable<Payment> payments)
        {
            const string sql = """
                INSERT INTO payments ("correlationId", "amount", "requestedAt", "gateway")
                VALUES (@CORRELATION_ID, @AMOUNT, @REQUESTED_AT, @GATEWAY)
            """;

            Payment[] failed = new Payment[payments is ICollection<Payment> c ? c.Count : 4];
            int index = 0;

            using var conn = await dbSource.OpenConnectionAsync();

            foreach (var p in payments)
            {
                try
                {
                    await using var cmd = new NpgsqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("CORRELATION_ID", p.correlationId);
                    cmd.Parameters.AddWithValue("AMOUNT", p.amount);
                    cmd.Parameters.AddWithValue("REQUESTED_AT", p.requestedAt);
                    cmd.Parameters.AddWithValue("GATEWAY", (short)p.gateway);

                    await cmd.ExecuteNonQueryAsync();
                }
                catch (NpgsqlException)
                {
                    await conn.CloseAsync();
                    await conn.OpenAsync();
                    failed[index++] = p;
                }
                catch (Exception)
                {
                    failed[index++] = p;
                }
            };

            await conn.CloseAsync();

            if (index > 0)
            { 
                for (int i = 1; i < index; i++)
                {
                    await processedQueue.EnqueueAsync(failed[i]);
                }
            }
        }

        public async IAsyncEnumerable<Payment> FindAll(
            [EnumeratorCancellation] CancellationToken cancel
            )
        {
            const string sql = @"
                SELECT *
                FROM payments
            ";

            using var conn = await dbSource.OpenConnectionAsync(cancel);
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync(cancel);

            while (await reader.ReadAsync(cancel))
            {
                cancel.ThrowIfCancellationRequested();

                yield return ReaderBuilderPayment(reader);
            }
        }

        public async Task<Payment?> FindById(
            Guid id,
            CancellationToken cancel = default)
        {
            const string sql = @"
                SELECT correlationId, amount, requestedAt
                FROM payments
                WHERE correlationId = @ID
                LIMIT 1
            ";

            using var conn = await dbSource.OpenConnectionAsync(cancel);
            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("ID", id);

            using var reader = await cmd.ExecuteReaderAsync(cancel);

            if (!await reader.ReadAsync(cancel))
                return null;

            return ReaderBuilderPayment(reader);
        }
    }
}
