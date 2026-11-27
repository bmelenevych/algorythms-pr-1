namespace pr1.Ui;

public interface IMenuItem
{
  public string Title { get; }
  public Action Callback { get; }
}
