using pr1.Ui;

namespace pr1.Tasks;

public class DiscountTask : IMenuItem
{
  public string Title => "Task 3";

  public Action Callback => () =>
  {
    Console.Write("Enter a price: ");
    var price = Convert.ToInt32(Console.ReadLine());

    if (price < 0)
    {
      Console.WriteLine("Price cannot be less than zero");
      return;
    }

    int discountPercentage;

    if (price < 1000) discountPercentage = 0;
    else if (price < 3000) discountPercentage = 5;
    else if (price < 5000) discountPercentage = 10;
    else discountPercentage = 15;

    var discount = price * discountPercentage / 100;
    price -= discount;

    Console.WriteLine($"Price with discount: {price}, discount: {discount} ({discountPercentage}%)");
  };
}
