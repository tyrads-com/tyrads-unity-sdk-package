using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Services.ResetService;

namespace TyrAds.Internal.Infrastructure.Services.MMP
{
    internal sealed class MMPAttributionService : IMMPAttributionService, IResettable
    {
        private TaskCompletionSource<TyradsMediaSourceInfo> _manualSet = NewTcs();

        public TyradsMediaSourceInfo ManualMediaSourceInfo { get; private set; }

        public void Reset()
        {
            ManualMediaSourceInfo = null;
            _manualSet.TrySetCanceled();
            _manualSet = NewTcs();
        }

        public void SetManualMediaSourceInfo(TyradsMediaSourceInfo info)
        {
            ManualMediaSourceInfo = info;

            if (info != null)
            {
                TyrLog.Debug($"Manual media source set: source={info.MediaSourceName}", LogTag.Analytics);
                _manualSet.TrySetResult(info);
            }
            else
            {
                TyrLog.Debug("Manual media source cleared", LogTag.Analytics);
                _manualSet = NewTcs();
            }
        }

        public async Task<TyradsMediaSourceInfo> ResolveAsync(int timeoutMs, CancellationToken cancellationToken)
        {
            if (ManualMediaSourceInfo != null)
            {
                return ManualMediaSourceInfo;
            }

            if (timeoutMs <= 0)
            {
                TyrLog.Warning(
                    $"MMP attribution resolve skipped, timeout must be greater than zero but was {timeoutMs}ms.",
                    LogTag.Analytics);

                return null;
            }

            using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(timeoutMs);

            Task<TyradsMediaSourceInfo> setTask = _manualSet.Task;
            TaskCompletionSource<bool> timeoutTcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
            using CancellationTokenRegistration reg = timeout.Token.Register(() => timeoutTcs.TrySetResult(true));

            Task completed = await Task.WhenAny(setTask, timeoutTcs.Task).ConfigureAwait(false);

            if (completed == setTask)
            {
                // Reset or Dispose can cancel the pending source while a caller is waiting on it.
                if (setTask.Status != TaskStatus.RanToCompletion)
                {
                    return null;
                }

                TyradsMediaSourceInfo result = setTask.Result;
                TyrLog.Debug($"Resolved MMP attribution: source={result.MediaSourceName}", LogTag.Analytics);
                return result;
            }

            cancellationToken.ThrowIfCancellationRequested();
            TyrLog.Warning($"MMP attribution timed out after {timeoutMs}ms", LogTag.Analytics);
            return null;
        }

        public void Dispose()
        {
            ManualMediaSourceInfo = null;
            _manualSet.TrySetCanceled();
        }

        private static TaskCompletionSource<TyradsMediaSourceInfo> NewTcs()
        {
            return new TaskCompletionSource<TyradsMediaSourceInfo>(TaskCreationOptions.RunContinuationsAsynchronously);
        }
    }
}
