using System;
using System.Threading;
using System.Threading.Tasks;

namespace ECommercePlatform.Payment
{
    public class UpiPayment : IPaymentStrategy
    {
        public Task<bool> PayAsync(decimal amount, CancellationToken ct)
        {
            Console.WriteLine($"Paid {amount:C} via UPI");
            return Task.FromResult(true);
        }
    }
}
