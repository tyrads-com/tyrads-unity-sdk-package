using System;

namespace TyrAds.Internal.Infrastructure.Services.Timer
{
    internal interface ITimerService
    {
        event Action<TimeSpan> TimerValueChanged;
        event Action TimerFinished;

        TimeSpan Remaining { get; }

        void Start();
        void SetTimerDuration(int durationInSeconds);
        void Pause();
        void Continue();
        void Stop();
        void Restart();
    }
}
