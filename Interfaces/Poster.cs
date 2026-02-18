namespace Interfaces;

public class Poster: IHasTitle, IPrintible
{
    public string Title{get;set;} = string.Empty;
    public void Print()
    {
        Console.WriteLine($"The poster title is {Title}");
    }
}
