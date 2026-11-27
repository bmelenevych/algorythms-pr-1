using pr1.Ui;

namespace pr1.Tasks;

public class MultiplicationTableTask : IMenuItem
{
  public string Title => "Task 10";

  public Action Callback => () =>
  {
    Console.WriteLine("Enter N: ");

    if (!int.TryParse(Console.ReadLine(), out var n) || n < 1)
    {
      Console.WriteLine("N must be a natural number (greater than 0)");
      return;
    }

    int cellWidth = (n * n).ToString().Length + 2;

    Console.Write(new string(' ', cellWidth));

    for (int col = 1; col <= n; col++)
      Console.Write(col.ToString().PadLeft(cellWidth));

    Console.WriteLine();

    for (int row = 1; row <= n; row++)
    {
      Console.Write(row.ToString().PadLeft(cellWidth));

      for (int col = 1; col <= n; col++)
        Console.Write((row * col).ToString().PadLeft(cellWidth));

      Console.WriteLine();
    }
  };
}
