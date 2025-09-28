using System.Collections.Generic;

namespace ECommercePlatform.Notifications
{
    public class NotificationService
    {
        private readonly List<Customer> _subscribers = new();
        public void Subscribe(Customer customer) => _subscribers.Add(customer);
        public void NotifyAll(string message)
        {
            foreach (var c in _subscribers)
                c.Notify(message);
        }
    }
}
