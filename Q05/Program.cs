enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Program
{
    static void Main()
    {
        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);
    }
}
