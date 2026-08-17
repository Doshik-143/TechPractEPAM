using System;
using System.Threading.Tasks;

namespace Calculations.ConsoleClient
{
    internal static class Program
    {
        /// <summary>
        /// Calculates the sum from 1 to n synchronously.
        /// The value of n is set by the user from the console.
        /// The user can change the boundary n during the calculation, which causes the calculation to be restarted,
        /// this should not crash the application.
        /// After receiving the result, be able to continue calculations without leaving the console.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public static async Task Main()
        {
            CancellationTokenSource? cancellationTokenSource = null;
            Task? currentCalculation = null;

            PrintWelcome();

            while (true)
            {
                string? input = Console.ReadLine();

                if (await ShouldExitAsync(input, cancellationTokenSource))
                {
                    break;
                }

                if (!TryReadNumber(input, out int n))
                {
                    continue;
                }

                cancellationTokenSource = await RestartCalculationAsync(n, cancellationTokenSource, currentCalculation, task => currentCalculation = task);
            }

            await WaitForCalculationAsync(currentCalculation);
            cancellationTokenSource?.Dispose();
        }

        private static void PrintWelcome()
        {
            Console.WriteLine("Async Sum Calculator");
            Console.WriteLine("Enter a positive integer.");
            Console.WriteLine("Type another number to restart calculation.");
            Console.WriteLine("Type 'exit' to quit.");
            Console.WriteLine();
        }

        /// <summary>
        /// Checks if the user wants to exit the application.
        /// </summary>
        /// <param name="input">User input string.</param>
        /// <param name="source">Current cancellation token source to cancel if exiting.</param>
        /// <returns>True if user wants to exit, false otherwise.</returns>
        private static async Task<bool> ShouldExitAsync(string? input, CancellationTokenSource? source)
        {
            if (!string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (source is not null)
            {
                // Using CancelAsync() for cooperative cancellation without blocking
                await source.CancelAsync();
            }

            return true;
        }

        private static bool TryReadNumber(string? input, out int number)
        {
            if (int.TryParse(input, out number) && number > 0)
            {
                return true;
            }

            Console.WriteLine("Invalid number.");
            return false;
        }

        private static async Task<CancellationTokenSource> RestartCalculationAsync(int n, CancellationTokenSource? oldSource, Task? currentTask, Action<Task> setTask)
        {
            if (oldSource is not null)
            {
                await oldSource.CancelAsync();
            }

            if (currentTask is not null)
            {
                try
                {
                    await currentTask;
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Previous calculation cancelled.");
                }
            }

            oldSource?.Dispose();

            var newSource = new CancellationTokenSource();

            var progress = new Progress<(int, long)>(value =>
            {
                string message = $"Progress: index = {value.Item1}, sum = {value.Item2}";
                try
                {
                    int width = Console.IsOutputRedirected ? 80 : Console.WindowWidth;
                    Console.Write($"\r{message.PadRight(width - 1)}");
                }
                catch
                {
                    Console.Write($"\r{message}");
                }
            });

            setTask(RunCalculationAsync(n, newSource.Token, progress));
            return newSource;
        }

        private static async Task WaitForCalculationAsync(Task? task)
        {
            if (task is null)
            {
                return;
            }

            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Calculation cancelled.");
            }
        }

        private static async Task RunCalculationAsync(int n, CancellationToken token, IProgress<(int, long)> progress)
        {
            try
            {
                Console.WriteLine();
                Console.WriteLine($"Starting calculation for n = {n}");

                long result = await Calculator.CalculateSumAsync(n, token, progress);

                Console.WriteLine();
                Console.WriteLine($"Result: {result}");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine();
                Console.WriteLine("Calculation cancelled.");
            }
        }
    }
}
