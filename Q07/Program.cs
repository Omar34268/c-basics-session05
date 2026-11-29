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
        Genre genre = Genre.Fiction;
        string genreText = genre.ToString();

        Console.WriteLine(genreText);
    }
}
