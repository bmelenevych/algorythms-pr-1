using pr1.Ui;

namespace pr1.Tasks;

public class TheBiggestNumberInInteger : IMenuItem
{
  public string Title => "Task 6";

  public Action Callback => () =>
  {
    Console.Write("Enter an natural integer: ");

    if (!int.TryParse(Console.ReadLine(), out var number) || number < 1)
    {
      Console.WriteLine("Number must be natural");
      return;
    }

    var biggestDigit = 0;
    var oldNumberValue = number;

    while (number > 1)
    {
      var currentDigit = number % 10;
      biggestDigit = Math.Max(biggestDigit, currentDigit);
      number /= 10;
    }

    Console.WriteLine($"The biggest digit of number {oldNumberValue} is {biggestDigit}");
  };
}
