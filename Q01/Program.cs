class Book
{
    private string password = "secret";

    public void ShowPassword()
    {
        Console.WriteLine(password);
    }
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        Console.WriteLine("Compile-time error: 'Book.password' is inaccessible due to its protection level");
        Console.WriteLine("Because private members can only be used inside the Book class");

        book.ShowPassword();
    }
}
