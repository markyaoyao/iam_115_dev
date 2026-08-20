using System.Threading.Channels;
using static Med3Core.IAMNC.Infrastructure.Models.BatchApprovalModels;

namespace Med3Core.IAMNC.Infrastructure
{
    public class BackgroundTaskQueue
    {

        private readonly Channel<BatchWorkItem> _queue;

        public BackgroundTaskQueue(int capacity = 1000)
        {
            // 建立有上限的 Channel，保護 Server 記憶體
            var options = new BoundedChannelOptions(capacity)
            {
                FullMode = BoundedChannelFullMode.Wait
            };
            _queue = Channel.CreateBounded<BatchWorkItem>(options);
        }

        // API 呼叫：推入佇列
        public async ValueTask QueueWorkItemAsync(BatchWorkItem item)
        {
            await _queue.Writer.WriteAsync(item);
        }

        // Worker 呼叫：讀取佇列
        public async ValueTask<BatchWorkItem> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }

 

    }
}
