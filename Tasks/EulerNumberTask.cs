using System.Globalization;
using pr1.Ui;

namespace pr1.Tasks;

public class EulerNumberTask : IMenuItem
{
  public string Title => "Task 8";

  public Action Callback => () =>
  {
    Console.WriteLine("Enter precision (e.g. 0.0001): ");
    var input = Console.ReadLine()?.Trim().Replace(',', '.') ?? string.Empty;

    if (!double.TryParse(input, CultureInfo.InvariantCulture, out var precision) || precision <= 0 || precision >= 1)
    {
      Console.WriteLine("Precision must be a number between 0 and 1");
      return;
    }

    var parts = input.Split('.');
    int decimalPlaces = parts.Length == 2 ? parts[1].TrimEnd('0').Length : 0;

    double e = 1.0;
    double term = 1.0;
    int n = 1;

    while (term >= precision)
    {
      e += term;
      n++;
      term /= n;
    }

    var format = $"F{decimalPlaces}";
    Console.WriteLine($"Approximate e: {e.ToString(format, CultureInfo.InvariantCulture)}");
    Console.WriteLine($"Exact Math.E:  {Math.E}");
  };
}
