using pr1.Ui;

namespace pr1.Tasks;

public class PaintingJobPrice : IMenuItem
{
  public string Title => "Task 2";

  public Action Callback => () =>
  {
    Console.WriteLine("Enter room dimensions (lenght, width, height, with space separator): ");
    var dimensions = Console.ReadLine()?
      .Trim()
      .Split(' ')
      .Select(d =>
      {
        var result = float.TryParse(d, out var dimension);
        return result && dimension > 0 ? (float?)dimension : null;
      })
      .ToList() ?? [null];

    Console.WriteLine("Enter square of windows and doors, paint consume per m2 and price of 1 litre (with space separator): ");
    var otherInfo = Console.ReadLine()?
      .Split(' ')
      .Select((d, index) =>
      {
        if (!float.TryParse(d, out var val)) return (float?)null;

        bool isValid = index < 2 ? val >= 0 : val > 0;
        return isValid ? val : null;
      })
      .ToList() ?? [null];

    if (dimensions.Any(d => d == null) || dimensions.Count != 3 ||
        otherInfo.Any(d => d == null) || otherInfo.Count != 4)
    {
      Console.WriteLine("Invalid input");
      return;
    }

    var wallSquare = (dimensions[0] * dimensions[2] + dimensions[1] * dimensions[2]) * 2 - otherInfo[0] - otherInfo[1];

    if (wallSquare <= 0)
    {
      Console.WriteLine("Wall square must be greather than zero");
      return;
    }

    var paintJobPrice = wallSquare * otherInfo[2] * otherInfo[3];
    Console.WriteLine($"Paint job price: {paintJobPrice}");
  };
}
