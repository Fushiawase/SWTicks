using System;
using System.Collections.Generic;
using System.Linq;

namespace Events
{
    internal class EventLock
    {
        internal int TargetHits;
        internal int CurrentHits;
        internal Action OnComplete;
    }
    
    public class EventBus : IEventBus
    {
        private readonly Dictionary<Type, object> eventsHistory = new();
        private readonly Dictionary<Type, List<object>> subscribers = new();
        private readonly Dictionary<Type, List<EventLock>> locks = new();

        public void AwaitLock<T>(int nbHits, Action callback) where T : struct
        {
            var type = typeof(T);
            if (!locks.ContainsKey(type)) locks.Add(type, new List<EventLock>());
            locks[type].Add(new EventLock { TargetHits = nbHits, CurrentHits = 0, OnComplete = callback });
        }
        
        public void Subscribe<T>(IEventHandler<T> handler, bool receiveLastEvent = false) where T : struct
        {
            var type = typeof(T);
            if (!subscribers.ContainsKey(type))
                subscribers.Add(type, new List<object>());
            subscribers[type].Add(handler);

            if (receiveLastEvent && eventsHistory.ContainsKey(type)) handler.Handle((T)eventsHistory[type]);
        }
        
        public void Unsubscribe<T>(IEventHandler<T> handler) where T : struct
        {
            var type = typeof(T);
            if (!subscribers.ContainsKey(type))
                return;
            subscribers[type].Remove(handler);
        }
 
        public void Publish<T>(T evt) where T : struct
        {
            var type = typeof(T);
            var handled = false;
            
            if (!eventsHistory.ContainsKey(type)) eventsHistory.Add(type, evt);
            else eventsHistory[type] = evt;
            
            if (subscribers.ContainsKey(type))
            {
                var handlers = new object[subscribers[type].Count];
                subscribers[type].CopyTo(handlers);
                handled = handlers.Length > 0;
                foreach (var handler in handlers.ToList())
                    ((IEventHandler<T>)handler).Handle(evt);
            }

            if (locks.ContainsKey(type))
            {
                var currentLocks = locks[type];
                handled = handled || currentLocks.Count > 0;
                var completedLocks = new List<EventLock>();
                currentLocks.ForEach(l =>
                {
                    l.CurrentHits++;
                    if (l.CurrentHits < l.TargetHits) return;

                    l.OnComplete();
                    completedLocks.Add(l);
                });
                
                currentLocks.RemoveAll(l => completedLocks.Contains(l));
            }

            // if (!handled)
            // {
            // Debug.LogWarning("No subscribed listener for event " + typeof(T));
            // }
        }
    }
}