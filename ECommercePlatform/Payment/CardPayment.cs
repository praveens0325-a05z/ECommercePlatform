using System;
using System.Threading;
using System.Threading.Tasks;

namespace ECommercePlatform.Payment
{
    public class CardPayment : IPaymentStrategy
    {
        public Task<bool> PayAsync(decimal amount, CancellationToken ct)
        {
            Console.WriteLine($"Paid {amount:C} via Card");
            return Task.FromResult(true);
        }
    }
}
