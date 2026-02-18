namespace Interfaces;

public class Magazine: IHasTitle, IPrintible
{
    public string Title{get;set;} = string.Empty;
    public void Print()
    {
        Console.WriteLine($"The magazine title is {Title}");
    }
}
