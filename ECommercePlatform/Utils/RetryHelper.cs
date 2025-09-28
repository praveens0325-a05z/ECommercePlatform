using System;
using System.Threading.Tasks;

namespace ECommercePlatform.Utils
{
    public static class RetryHelper
    {
        public static async Task<T> RetryOnTransientAsync<T>(Func<Task<T>> action, int maxAttempts = 3, int baseDelayMs = 200)
        {
            if (maxAttempts < 1) throw new ArgumentOutOfRangeException(nameof(maxAttempts));
            int attempts = 0;
            Exception? last = null;
            while (attempts < maxAttempts)
            {
                try
                {
                    return await action().ConfigureAwait(false);
                }
                catch (Exception ex) when (IsTransient(ex))
                {
                    attempts++;
                    last = ex;
                    var delay = baseDelayMs * (int)Math.Pow(2, attempts - 1);
                    await Task.Delay(delay).ConfigureAwait(false);
                }
            }
            throw last ?? new InvalidOperationException("Retry failed.");
        }

        private static bool IsTransient(Exception ex)
        {
            return ex is not ArgumentException;
        }
    }
}
