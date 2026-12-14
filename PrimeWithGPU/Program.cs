namespace PrimeWithGPU
{
  internal class Program
  {
    static void Main()
    {
      Action<string> Display = (message) => Console.WriteLine(message);
      Display("Starting PrimeWithGPU...");
      var startNumber = 2;
      var endNumber = 1_000;
      for (int i = startNumber; i <= endNumber; i++)
      {
        if (IsPrimeWithGpu(i))
        {
          Display($"{i} is prime.");
        }
      }



      Display("Press any key to exit...");
      Console.ReadKey();
    }

    private static bool IsPrimeWithGpu(int number)
    {
      
    }

    private static bool IsPrimeWithCpu(int number)
    {
      if (number < 2) return false;
      if (number == 2 || number == 3 || number == 5 || number == 7) return true;
      if (number % 2 == 0 || number % 3 == 0 || number % 5 == 0 || number % 7 == 0) return false;

      for (int i = 11; i * i < number; i += 2)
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
