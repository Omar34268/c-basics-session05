class Book
{
    internal int copiesInStock = 5;
}

class Program
{
    static void Main()
    {
        Book book = new Book();
        Console.WriteLine(book.copiesInStock);

        // Yes it compiles
        // Why: internal members can be used anywhere inside the same project (assembly)
    }
}
