enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    public string Title = "";
    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new Book();
        book.Genre = Genre.Science;

        Console.WriteLine(book.Genre);
    }
}
