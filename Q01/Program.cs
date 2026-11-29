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

        book.ShowPassword();

        // Console.WriteLine(book.password);
        // Compile-time error: 'Book.password' is inaccessible due to its protection level
        // Why: private members can only be used inside the Book class itself
    }
}
