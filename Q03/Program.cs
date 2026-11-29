class Book
{
    public string Title = "";
}

class Program
{
    static void Main()
    {
        Book book = new Book();
        book.Title = "Clean Code";

        Console.WriteLine(book.Title);
    }
}
