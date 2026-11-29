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
        string genreText = "Mystery";
        Genre genre;

        if (Enum.TryParse(genreText, out genre))
        {
            Console.WriteLine(genre);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
