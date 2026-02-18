namespace Interfaces;

public class Book:IPrintible, IHasTitle, IHasAuthor
{
    public string Title{get;set;} = string.Empty;
    public string Author{get;set;} = string.Empty;

    public void Print()
    {
        Console.WriteLine($"The book {Title} is written by {Author}.");
    }

}
