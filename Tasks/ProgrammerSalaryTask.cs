using pr1.Ui;

namespace pr1.Tasks;

public class ProgrammerSalaryTask : IMenuItem
{
  public string Title => "Task 1";

  public Action Callback => () =>
  {
    Console.Write("Enter working hours: ");
    var workingHours = Convert.ToInt32(Console.ReadLine());

    Console.Write("Enter per hour rate: ");
    var hourRate = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Enter bonus percentage to salary (0-100): ");
    var bonusPercentage = Convert.ToSingle(Console.ReadLine());

    if (workingHours < 0 || hourRate < 0 || bonusPercentage < 0 || bonusPercentage > 100)
    {
      Console.WriteLine("Invalid input");
      return;
    }

    var salary = workingHours * hourRate * (100 + bonusPercentage) / 100;
    Console.WriteLine($"Salary is: {salary}");
  };
}
