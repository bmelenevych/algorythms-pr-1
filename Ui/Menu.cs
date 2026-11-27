namespace pr1.Ui;

public class Menu(string title)
{
  public string Title => title;
  private int _currentIndex = 1;
  private readonly Dictionary<string, IMenuItem> _menuItems = [];

  public Menu Add(IMenuItem item)
  {
    _menuItems.Add(_currentIndex++.ToString(), item);

    return this;
  }

  public void Start()
  {
    while (true)
    {
      PrintMenu();

      Console.Write("\nEnter an item: ");
      var input = Console.ReadLine()?.Trim() ?? string.Empty;
      var menuItem = _menuItems.GetValueOrDefault(input);

      if (input == "exit") break;

      if (menuItem == null)
      {
        Console.WriteLine("Incorrect item specified");
        ShowPendingMessage();
        continue;
      }

      menuItem.Callback();
      ShowPendingMessage();
    }
  }

  private static void ShowPendingMessage()
  {
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
  }

  private void PrintMenu()
  {
    Console.Clear();
    Console.WriteLine(Title);

    foreach (var (index, item) in _menuItems)
      Console.WriteLine($"{index}. {item.Title}");

    Console.WriteLine("\nType exit to exit...");
  }
}
