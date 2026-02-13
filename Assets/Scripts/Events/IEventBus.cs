using System;

namespace Events
{
    public interface IEventBus
    {
        void Subscribe<T>(IEventHandler<T> handler, bool receiveLastEvent = false) where T : struct;
        void Unsubscribe<T>(IEventHandler<T> handler) where T : struct;
        void Publish<T>(T evt) where T : struct;
        void AwaitLock<T>(int nbHits, Action callback) where T : struct;
    }
}