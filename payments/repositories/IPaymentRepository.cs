using rinha_backend_c_.payments.models;

namespace rinha_backend_c_.payments.repository
{
    public interface IPaymentRepository
    {
        public Task<Payment?> FindById(Guid id, CancellationToken cancel);
        public Task Save(IEnumerable<Payment> payments);
        public IAsyncEnumerable<Payment> FindAll(CancellationToken cancel = default);
    }
}
