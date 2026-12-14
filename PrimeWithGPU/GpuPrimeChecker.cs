using ILGPU.Runtime;
using ILGPU.Runtime.Cuda;

namespace PrimeWithGPU
{
  public sealed class GpuPrimeChecker : IDisposable
  {
    private readonly ILGPU.Context _context;
    private readonly ILGPU.Runtime.Accelerator _accelerator;
    private readonly Action<ILGPU.Index1D, ILGPU.ArrayView<int>, int> _kernel;

    public GpuPrimeChecker()
    {
      _context = ILGPU.Context.Create(builder => builder.Cuda());
      try
      {
        _accelerator = _context.CreateCudaAccelerator(0);
        _kernel = _accelerator.LoadAutoGroupedStreamKernel<ILGPU.Index1D, ILGPU.ArrayView<int>, int>(MarkDivisorsKernel);
      }
      catch
      {
        _context.Dispose();
        throw;
      }
    }

    public bool IsPrime(int number)
    {
      if (number < 2) return false;
      if (number == 2 || number == 3 || number == 5 || number == 7) return true;
      if (number % 2 == 0 || number % 3 == 0 || number % 5 == 0 || number % 7 == 0) return false;

      var maxDivisor = (int)Math.Sqrt(number);
      var divisorCount = (maxDivisor - 3) / 2 + 1;
      if (divisorCount <= 0) return true;

      using var divisors = _accelerator.Allocate1D<int>(divisorCount);
      _kernel(divisorCount, divisors.View, number);
      return Array.IndexOf(divisors.GetAsArray1D(), 1) < 0;
    }

    public void Dispose()
    {
      _accelerator.Dispose();
      _context.Dispose();
    }

    private static void MarkDivisorsKernel(ILGPU.Index1D index, ILGPU.ArrayView<int> results, int number)
    {
      var divisor = index.X * 2 + 3;
      results[index] = number % divisor == 0 ? 1 : 0;
    }
  }
}
