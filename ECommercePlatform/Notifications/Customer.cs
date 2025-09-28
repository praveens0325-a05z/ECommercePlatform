using Microsoft.Extensions.Logging;

namespace ECommercePlatform.Notifications
{
    public class Customer
    {
        public string Id { get; }
        public string Email { get; }
        private readonly ILogger<Customer> _logger;

        public Customer(string id, string email, ILogger<Customer> logger)
        {
            Id = id;
            Email = email;
            _logger = logger;
        }

        public void Notify(string message)
        {
            _logger.LogInformation($"Notify {Id}: {message}");
        }
    }
}
