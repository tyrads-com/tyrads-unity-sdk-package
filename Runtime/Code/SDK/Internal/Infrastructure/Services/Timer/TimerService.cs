using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.Timer
{
    internal class TimerService : ITimerService
    {
        private enum TimerState
        {
            Idle,
            Running,
            Paused,
        }

        private static readonly TimeSpan _tickInterval = TimeSpan.FromSeconds(1);

        public event Action<TimeSpan> TimerValueChanged;
        public event Action TimerFinished;

        private TimeSpan _duration;
        private TimerState _state;
        private CancellationTokenSource _cts;

        public TimeSpan Remaining { get; private set; }

        public void Start()
        {
            if (_state == TimerState.Running)
            {
                TyrLog.Warning("Timer already running.", LogTag.Core);
                return;
            }

            ResetState();

            Remaining = _duration;
            _cts = new CancellationTokenSource();
            _state = TimerState.Running;

            _ = RunAsync(_cts.Token);
        }

        private void UpdateRemaining(TimeSpan value)
        {
            Remaining = value < TimeSpan.Zero ? TimeSpan.Zero : value;
            TimerValueChanged.TryToCall(Remaining);
        }

        private void ResetState()
        {
            _state = TimerState.Idle;
            CancellationTokenSourceUtility.ReleaseAndNullify(ref _cts);
            Remaining = TimeSpan.Zero;
        }

        public void SetTimerDuration(int durationInSeconds)
        {
            ResetState();
            _duration = TimeSpan.FromSeconds(durationInSeconds);
            Remaining = _duration;
        }

        public void Pause()
        {
            if (_state != TimerState.Running)
            {
                return;
            }

            _state = TimerState.Paused;
            CancellationTokenSourceUtility.ReleaseAndNullify(ref _cts);
        }

        public void Continue()
        {
            if (_state != TimerState.Paused)
            {
                return;
            }

            _cts = new CancellationTokenSource();
            _state = TimerState.Running;

            _ = RunAsync(_cts.Token);
        }

        public void Stop()
        {
            ResetState();
        }

        public void Restart()
        {
            Stop();
            Start();
        }

        private async Task RunAsync(CancellationToken cancellationToken)
        {
            DateTime lastTick = DateTime.UtcNow;

            while (Remaining > TimeSpan.Zero)
            {
                try
                {
                    await Task.Delay(_tickInterval, cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    return;
                }

                DateTime now = DateTime.UtcNow;
                TimeSpan elapsed = now - lastTick;
                lastTick = now;

                UpdateRemaining(Remaining - elapsed);
            }

            TimerFinished.TryToCall();
            Stop();
        }
    }
}
