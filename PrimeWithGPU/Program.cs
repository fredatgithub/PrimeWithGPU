using System.Diagnostics;

namespace PrimeWithGPU
{
  internal class Program
  {
    static void Main()
    {
      using var gpu = new GpuPrimeChecker();
      Action<string> Display = (message) => Console.WriteLine(message);
      Display("Starting PrimeWithGPU...");
      var startNumber = 2;
      var endNumber = 1_000_000;

      var cpuPrimes = new List<int>();
      var cpuTimer = Stopwatch.StartNew();
      for (int i = startNumber; i <= endNumber; i++)
      {
        if (IsPrimeWithCpu(i))
        {
          cpuPrimes.Add(i);
        }
      }

      cpuTimer.Stop();

      _ = IsPrimeWithGpu(11, gpu);
      var gpuPrimes = new List<int>();
      var gpuTimer = Stopwatch.StartNew();
      for (int i = startNumber; i <= endNumber; i++)
      {
        if (IsPrimeWithGpu(i, gpu))
        {
          gpuPrimes.Add(i);
        }
      }

      gpuTimer.Stop();

      if (!cpuPrimes.SequenceEqual(gpuPrimes))
      {
        throw new InvalidOperationException("CPU and GPU prime results do not match.");
      }

      foreach (var prime in gpuPrimes)
      {
        Display($"{prime} is prime.");
      }

      Display($"CPU: {FormatElapsed(cpuTimer.Elapsed)}");
      Display($"GPU (including transfers): {FormatElapsed(gpuTimer.Elapsed)}");

      Display("Press any key to exit...");
      Console.ReadKey();
    }

    private static bool IsPrimeWithGpu(int number, GpuPrimeChecker gpu)
    {
      return gpu.IsPrime(number);
    }

    private static string FormatElapsed(TimeSpan elapsed)
    {
      return $"{(int)elapsed.TotalHours:00}h{elapsed.Minutes:00}m{elapsed.Seconds:00}s{elapsed.Milliseconds:000}ms";
    }

    private static bool IsPrimeWithCpu(int number)
    {
      if (number < 2) return false;
      if (number == 2 || number == 3 || number == 5 || number == 7) return true;
      if (number % 2 == 0 || number % 3 == 0 || number % 5 == 0 || number % 7 == 0) return false;

      for (int i = 11; i <= number / i; i += 2)
      {
        if (number % i == 0)
        {
          return false;
        }
      }

      return true;
    }
  }
}
