using pr1.Tasks;
using pr1.Ui;

var menu = new Menu("Practice 1");

menu.Add(new ProgrammerSalaryTask())
  .Add(new PaintingJobPrice())
  .Add(new DiscountTask())
  .Add(new ParkingTask())
  .Add(new LeapYearTask())
  .Add(new TheBiggestNumberInInteger())
  .Add(new PerfectNumbersTask())
  .Add(new EulerNumberTask())
  .Add(new StudentGradesTask())
  .Add(new MultiplicationTableTask());

menu.Start();
