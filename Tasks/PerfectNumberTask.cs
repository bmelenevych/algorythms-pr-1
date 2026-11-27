using pr1.Ui;

namespace pr1.Tasks;

public class PerfectNumbersTask : IMenuItem
{
  public string Title => "Task 7";

  public Action Callback => () =>
  {
    Console.Write("Enter N: ");

    if (!int.TryParse(Console.ReadLine(), out var n) || n < 1)
    {
      Console.WriteLine("N must be a natural number");
      return;
    }

    var perfectNumbers = new List<int>();

    for (var number = 2; number <= n; number++)
    {
      var divisorsSum = 1;

      for (var d = 2; d * d <= number; d++)
      {
        if (number % d != 0) continue;

        divisorsSum += d;
        var pairDivisor = number / d;

        if (pairDivisor != d) divisorsSum += pairDivisor;
      }

      if (divisorsSum == number) perfectNumbers.Add(number);
    }

    if (perfectNumbers.Count == 0)
    {
      Console.WriteLine($"No perfect numbers found between 1 and {n}");
      return;
    }

    Console.WriteLine($"Perfect numbers from 1 to {n}: {string.Join(", ", perfectNumbers)}");
  };
}
