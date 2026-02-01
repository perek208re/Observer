using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer.Observer
{
    public class Observer
    {
        private Dictionary<string, List<IObserver>> subs =
                new Dictionary<string, List<IObserver>>();
        public Observer() { }

        public void Subscribe(string eventType, IObserver listener)
        {
            if (!subs.ContainsKey(eventType))
            {
                subs[eventType] = new List<IObserver>();
            }

            subs[eventType].Add(listener);
        }
        public void Unsubscribe(string eventType, IObserver listener)
        {
            if (subs.ContainsKey(eventType))
            {
                subs[eventType].Remove(listener);
            }
        }

        public void Notify(string eventType, string data)
        {
            if (subs.ContainsKey(eventType))
            {
                foreach (var sub in subs[eventType])
                {
                    sub.Update(data);
                }
            }
        }

    }
}
