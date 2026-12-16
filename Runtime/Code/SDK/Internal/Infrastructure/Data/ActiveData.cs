using System;
using System.Collections.Generic;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Data
{
    internal class ActiveData<T> : IDisposable
    {
        private readonly List<Action<T>> _subscriptions = new();

        public T Value { get; private set; }
        public bool HasValue { get; private set; }

        public ActiveData(T initialValue)
        {
            Value = initialValue;
            HasValue = true;
        }

        public void Dispose()
        {
            while (_subscriptions.Count > 0)
            {
                _subscriptions.RemoveAt(0);
            }
        }

        public void Subscribe(Action<T> subscriber, bool initializeOnSubscription = true)
        {
            if (initializeOnSubscription && HasValue)
            {
                subscriber.TryToCall(Value);
            }

            _subscriptions.Add(subscriber);
        }

        public void Unsubscribe(Action<T> subscriber)
        {
            _subscriptions.Remove(subscriber);
        }

        public virtual void SetValue(T value)
        {
            Value = value;
            HasValue = true;

            foreach (Action<T> subscription in _subscriptions)
            {
                subscription.TryToCall(Value);
            }
        }
    }
}
