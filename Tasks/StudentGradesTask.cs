using pr1.Ui;

namespace pr1.Tasks;

public class StudentGradesTask : IMenuItem
{
  public string Title => "Task 9";

  public Action Callback => () =>
  {
    int count = 0;
    int passedCount = 0;
    int maxGrade = int.MinValue;
    int minGrade = int.MaxValue;

    Console.WriteLine("Enter student grades (0-100). Enter -1 to finish:");

    while (true)
    {
      if (!int.TryParse(Console.ReadLine(), out var grade))
      {
        Console.WriteLine("Invalid input. Enter an integer grade (0-100): ");
        continue;
      }

      if (grade == -1) break;

      if (grade < 0 || grade > 100)
      {
        Console.WriteLine("Grade must be between 0 and 100: ");
        continue;
      }

      count++;

      if (grade > maxGrade) maxGrade = grade;
      if (grade < minGrade) minGrade = grade;
      if (grade >= 60) passedCount++;
    }

    if (count == 0)
    {
      Console.WriteLine("No grades were entered.");
      return;
    }

    double passPercentage = (double)passedCount / count * 100;

    Console.WriteLine($"Highest grade: {maxGrade}");
    Console.WriteLine($"Lowest grade:  {minGrade}");
    Console.WriteLine($"Passed (>= 60): {passedCount} of {count} ({passPercentage:F2}%)");
  };
}
