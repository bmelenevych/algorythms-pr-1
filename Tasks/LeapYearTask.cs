using pr1.Ui;

namespace pr1.Tasks;

public class LeapYearTask : IMenuItem
{
  public string Title => "Task 5";

  public Action Callback => () =>
  {
    Console.Write("Enter a year: ");

    if (!int.TryParse(Console.ReadLine(), out var year) || year <= 0)
    {
      Console.WriteLine("Year must be a positive integer");
      return;
    }

    bool isLeap;

    if (year % 400 == 0) isLeap = true;
    else if (year % 100 == 0) isLeap = false;
    else if (year % 4 == 0) isLeap = true;
    else isLeap = false;

    var februaryDays = isLeap ? 29 : 28;
    var yearType = isLeap ? "leap" : "common";

    Console.WriteLine($"Year {year} is {yearType}. Days in February: {februaryDays}");
  };
}
