namespace NumberTheory;

public static class SieveOfEratosthenes
{
    /// <summary>
    /// Generates a sequence of prime numbers up to the specified limit using a sequential approach.
    /// </summary>
    /// <param name="n">The upper limit for generating prime numbers.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> containing prime numbers up to the specified limit.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the input <paramref name="n"/> is less than or equal to 0.</exception>
    public static IEnumerable<int> GetPrimeNumbersSequentialAlgorithm(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);

        if (n < 2)
        {
            return [];
        }

        return GetPrimeNumbersSequentialIterator(n);
    }

    /// <summary>
    /// Generates a sequence of prime numbers up to the specified limit using a modified sequential approach.
    /// </summary>
    /// <param name="n">The upper limit for generating prime numbers.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> containing prime numbers up to the specified limit.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the input <paramref name="n"/> is less than or equal to 0.</exception>
    public static IEnumerable<int> GetPrimeNumbersModifiedSequentialAlgorithm(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);

        if (n < 2)
        {
            return [];
        }

        return GetPrimeNumbersModifiedSequentialIterator(n);
    }

    /// <summary>
    /// Generates a sequence of prime numbers up to the specified limit using a concurrent approach by data decomposition.
    /// </summary>
    /// <param name="n">The upper limit for generating prime numbers.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> containing prime numbers up to the specified limit.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the input <paramref name="n"/> is less than or equal to 0.</exception>
    public static IEnumerable<int> GetPrimeNumbersConcurrentDataDecomposition(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);

        if (n < 2)
        {
            return [];
        }

        return GetPrimeNumbersConcurrentDataDecompositionIterator(n);
    }

    /// <summary>
    /// Generates a sequence of prime numbers up to the specified limit using a concurrent approach by "basic" primes decomposition.
    /// </summary>
    /// <param name="n">The upper limit for generating prime numbers.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> containing prime numbers up to the specified limit.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the input <paramref name="n"/> is less than or equal to 0.</exception>
    public static IEnumerable<int> GetPrimeNumbersConcurrentBasicPrimesDecomposition(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);

        if (n < 2)
        {
            return [];
        }

        return GetPrimeNumbersConcurrentBasicPrimesDecompositionIterator(n);
    }

    /// <summary>
    /// Generates a sequence of prime numbers up to the specified limit using thread pool and signaling construct.
    /// </summary>
    /// <param name="n">The upper limit for generating prime numbers.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> containing prime numbers up to the specified limit.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the input <paramref name="n"/> is less than or equal to 0.</exception>
    public static IEnumerable<int> GetPrimeNumbersConcurrentWithThreadPool(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);

        if (n < 2)
        {
            return [];
        }

        return GetPrimeNumbersConcurrentWithThreadPoolIterator(n);
    }

    private static IEnumerable<int> GetPrimeNumbersSequentialIterator(int n)
    {
        bool[] isPrime = CreatePrimeArray(n);

        int limit = (int)Math.Sqrt(n);

        for (int i = 2; i <= limit; i++)
        {
            if (!isPrime[i])
            {
                continue;
            }

            for (int j = i * i; j <= n; j += i)
            {
                isPrime[j] = false;
            }
        }

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
            {
                yield return i;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersModifiedSequentialIterator(int n)
    {
        bool[] isPrime = CreatePrimeArray(n);
        int limit = (int)Math.Sqrt(n);

        List<int> basePrimes = GetBasePrimes(isPrime, limit);

        foreach (int prime in basePrimes)
        {
            int start = GetFirstMultiple(prime, limit + 1);

            for (int j = start; j <= n; j += prime)
            {
                isPrime[j] = false;
            }
        }

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
            {
                yield return i;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersConcurrentDataDecompositionIterator(int n)
    {
        bool[] isPrime = CreatePrimeArray(n);
        int limit = (int)Math.Sqrt(n);

        List<int> basePrimes = GetBasePrimes(isPrime, limit);

        int threadCount = Environment.ProcessorCount;
        int rangeStart = limit + 1;
        int rangeLength = n - rangeStart + 1;
        int chunkSize = (rangeLength + threadCount - 1) / threadCount;

        Thread[] workers = new Thread[threadCount];

        for (int t = 0; t < threadCount; t++)
        {
            int workerRangeStart = rangeStart + (t * chunkSize);
            int workerRangeEnd = Math.Min(workerRangeStart + chunkSize - 1, n);

            workers[t] = new Thread(() =>
            {
                foreach (int prime in basePrimes)
                {
                    int firstMultiple = GetFirstMultiple(prime, workerRangeStart);

                    for (int j = firstMultiple; j <= workerRangeEnd; j += prime)
                    {
                        isPrime[j] = false;
                    }
                }
            });

            workers[t].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
            {
                yield return i;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersConcurrentBasicPrimesDecompositionIterator(int n)
    {
        bool[] isPrime = CreatePrimeArray(n);
        int limit = (int)Math.Sqrt(n);

        List<int> basePrimes = GetBasePrimes(isPrime, limit);

        int threadCount = Math.Min(Environment.ProcessorCount, basePrimes.Count);
        int chunkSize = (basePrimes.Count + threadCount - 1) / threadCount;

        Thread[] workers = new Thread[threadCount];

        for (int t = 0; t < threadCount; t++)
        {
            int from = t * chunkSize;
            int to = Math.Min(from + chunkSize, basePrimes.Count);

            workers[t] = new Thread(() =>
            {
                for (int index = from; index < to; index++)
                {
                    int prime = basePrimes[index];

                    int firstMultiple = GetFirstMultiple(prime, limit + 1);

                    for (int j = firstMultiple; j <= n; j += prime)
                    {
                        isPrime[j] = false;
                    }
                }
            });

            workers[t].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
            {
                yield return i;
            }
        }
    }

    private static IEnumerable<int> GetPrimeNumbersConcurrentWithThreadPoolIterator(int n)
    {
        bool[] isPrime = CreatePrimeArray(n);
        int limit = (int)Math.Sqrt(n);

        List<int> basePrimes = GetBasePrimes(isPrime, limit);

        int remainingWork = basePrimes.Count;

        using ManualResetEvent resetEvent = new(false);

        foreach (int prime in basePrimes)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    int firstMultiple = GetFirstMultiple(prime, limit + 1);

                    for (int j = firstMultiple; j <= n; j += prime)
                    {
                        isPrime[j] = false;
                    }
                }
                finally
                {
                    if (Interlocked.Decrement(ref remainingWork) == 0)
                    {
                        resetEvent.Set();
                    }
                }
            });
        }

        resetEvent.WaitOne();

        for (int i = 2; i <= n; i++)
        {
            if (isPrime[i])
            {
                yield return i;
            }
        }
    }

    /// <summary>
    /// Creates and initializes a boolean array for prime number detection.
    /// </summary>
    /// <param name="n">The upper limit for prime number generation.</param>
    /// <returns>
    /// A boolean array where each element is initially marked as a potential prime number.
    /// </returns>
    private static bool[] CreatePrimeArray(int n)
    {
        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);

        isPrime[0] = false;
        isPrime[1] = false;

        return isPrime;
    }

    /// <summary>
    /// Creates and initializes a boolean array for prime number detection.
    /// </summary>
    /// <returns>
    /// A boolean array where each element is initially marked as a potential prime number.
    /// </returns>
    private static List<int> GetBasePrimes(bool[] isPrime, int limit)
    {
        // Only need to check up to sqrt(limit) since any composite <= limit
        // must have a prime factor <= sqrt(limit)
        for (int i = 2; i * i <= limit; i++)
        {
            if (!isPrime[i])
            {
                continue;
            }

            for (int j = i * i; j <= limit; j += i)
            {
                isPrime[j] = false;
            }
        }

        List<int> basePrimes = [];

        for (int i = 2; i <= limit; i++)
        {
            if (isPrime[i])
            {
                basePrimes.Add(i);
            }
        }

        return basePrimes;
    }

    /// <summary>
    /// Finds the first multiple of the specified prime number within the given range.
    /// </summary>
    /// <param name="prime">The prime number.</param>
    /// <param name="rangeStart">
    /// The first value of the range where the search begins.
    /// </param>
    /// <returns>
    /// The first multiple of <paramref name="prime"/> that belongs to the specified range.
    /// </returns>
    private static int GetFirstMultiple(int prime, int rangeStart)
    {
        return Math.Max(prime * prime, FindNearest(rangeStart, prime));
    }

    /// <summary>
    /// Finds the smallest multiple of the specified divisor that is greater than
    /// or equal to the specified value.
    /// </summary>
    /// <param name="value">
    /// The minimum acceptable value.
    /// </param>
    /// <param name="divisor">
    /// The divisor whose multiple should be found.
    /// </param>
    /// <returns>
    /// The nearest multiple of <paramref name="divisor"/> that is greater than
    /// or equal to <paramref name="value"/>.
    /// </returns>
    private static int FindNearest(int value, int divisor)
    {
        return ((value + divisor - 1) / divisor) * divisor;
    }
}
