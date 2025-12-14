using System.Threading.Channels;

namespace rinha_backend_c_.workers
{
    public class MessageQueue<T> where T : class
    {
        public readonly Channel<T> Queue;

        public MessageQueue()
        {
            Queue = Channel.CreateUnbounded<T>(new UnboundedChannelOptions
            {
                SingleReader = false,
                SingleWriter = false,
                AllowSynchronousContinuations = false
            });
        }

        public int Count => Queue.Reader.Count;

        public async Task EnqueueAsync(T request, CancellationToken cancellationToken = default)
        {
            await Queue.Writer.WriteAsync(request, cancellationToken);
        }

        public async Task<T> DequeueAsync(CancellationToken cancellationToken = default)
        { 
            return await Queue.Reader.ReadAsync(cancellationToken);
        }

        public async Task<bool> WaitToReadAsync(CancellationToken cancellationToken = default)
        {
            return await Queue.Reader.WaitToReadAsync(cancellationToken);
        }

        public async Task<IEnumerable<T>> ReadAllAsync(CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(Queue.Reader.ReadAllAsync(cancellationToken).ToBlockingEnumerable());
        }
    }
}
