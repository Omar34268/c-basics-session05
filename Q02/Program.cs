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

        Console.WriteLine("Yes it compiles, because internal can be used anywhere in the same project");
    }
}
