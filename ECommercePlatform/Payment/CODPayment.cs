using System;
using System.Threading;
using System.Threading.Tasks;

namespace ECommercePlatform.Payment
{
    public class CODPayment : IPaymentStrategy
    {
        public Task<bool> PayAsync(decimal amount, CancellationToken ct)
        {
            Console.WriteLine($"Payment of {amount:C} will be collected on delivery (COD)");
            return Task.FromResult(true);
        }
    }
}
