using pr1.Ui;

namespace pr1.Tasks;

public class ParkingTask : IMenuItem
{
  public string Title => "Task 4";

  public Action Callback => () =>
  {
    Console.Write("Enter parking hours: ");

    if (!int.TryParse(Console.ReadLine(), out var hours) || hours <= 0)
    {
      Console.WriteLine("Hours must be a positive integer");
      return;
    }

    int cost = 30;

    if (hours > 8) cost = 150;
    else cost += (hours - 1) * 20;

    Console.WriteLine($"Parking cost: {cost} UAH");
  };
}
