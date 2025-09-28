using System.Threading;
using System.Threading.Tasks;

namespace ECommercePlatform.Payment
{
    public interface IPaymentStrategy
    {
        Task<bool> PayAsync(decimal amount, CancellationToken ct);
    }
}
