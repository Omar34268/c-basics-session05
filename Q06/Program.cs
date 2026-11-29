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
        int genreNumber = 1;
        Genre genre = (Genre)genreNumber;

        Console.WriteLine(genre);
    }
}
