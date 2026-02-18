using Interfaces;

List<IPrintible> printibles = new List<IPrintible>()
{
    new Book{ Title = "40 rules of love", Author = "Shafak"},
    new Magazine{ Title = "Football"},
    new Poster{ Title = "Education" },
    new NewsPaper{ Title = "Vatan" }
};

foreach (var printible in printibles)
{
    printible.Print();
    if(printible is IHasAuthor hasAuthor)
    {
        System.Console.WriteLine($"----- The author is {hasAuthor.Author} -----");
    }
}