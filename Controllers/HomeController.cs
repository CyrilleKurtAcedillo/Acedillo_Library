using Acedillo_Library.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using static Acedillo_Library.Models.Books;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var lib = new Library();

        var authors = new[]
        {
            new Author { Name = "Jane Austen" },
            new Author { Name = "F. Scott Fitzgerald" },
            new Author { Name = "Harper Lee" },
            new Author { Name = "George Orwell" },
            new Author { Name = "Gabriel García Márquez" },
            new Author { Name = "J.D. Salinger" },
            new Author { Name = "Fyodor Dostoevsky" },
            new Author { Name = "Leo Tolstoy" },
            new Author { Name = "J.R.R. Tolkien" },
            new Author { Name = "Homer" }
        };

        var books = new[]
        {
            new Book
            {
                Title = "Pride and Prejudice",
                Author = authors[0],
                BookGenre = Genre.Classic_Literature,
                LastBorrowed = DateTime.Now.AddDays(-10),
                LastReturned = DateTime.Now.AddDays(-5)
            },
            new Book
            {
                Title = "The Great Gatsby",
                Author = authors[1],
                BookGenre = Genre.Historical_Fiction,
                LastBorrowed = DateTime.Now.AddDays(-15),
                LastReturned = DateTime.Now.AddDays(-7)
            },
            new Book
            {
                Title = "To Kill a Mockingbird",
                Author = authors[2],
                BookGenre = Genre.Classic_Literature,
                LastBorrowed = DateTime.Now.AddDays(-20),
                LastReturned = DateTime.Now.AddDays(-10)
            },
            new Book
            {
                Title = "1984",
                Author = authors[3],
                BookGenre = Genre.Fiction,
                LastBorrowed = DateTime.Now.AddDays(-25),
                LastReturned = DateTime.Now.AddDays(-12)
            },
            new Book
            {
                Title = "One Hundred Years of Solitude",
                Author = authors[4],
                BookGenre = Genre.Historical_Fiction,
                LastBorrowed = DateTime.Now.AddDays(-30),
                LastReturned = DateTime.Now.AddDays(-20)
            },
            new Book
            {
                Title = "The Catcher in the Rye",
                Author = authors[5],
                BookGenre = Genre.Fiction,
                LastBorrowed = DateTime.Now.AddDays(-35),
                LastReturned = DateTime.Now.AddDays(-25)
            },
            new Book
            {
                Title = "Crime and Punishment",
                Author = authors[6],
                BookGenre = Genre.Tragedy,
                LastBorrowed = DateTime.Now.AddDays(-40),
                LastReturned = DateTime.Now.AddDays(-30)
            },
            new Book
            {
                Title = "Anna Karenina",
                Author = authors[7],
                BookGenre = Genre.Classic_Literature,
                LastBorrowed = DateTime.Now.AddDays(-45),
                LastReturned = DateTime.Now.AddDays(-35)
            },
            new Book
            {
                Title = "The Lord of the Rings",
                Author = authors[8],
                BookGenre = Genre.Fantasy,
                LastBorrowed = DateTime.Now.AddDays(-50),
                LastReturned = DateTime.Now.AddDays(-40)
            },
            new Book
            {
                Title = "The Odyssey",
                Author = authors[9],
                BookGenre = Genre.Classic_Literature,
                LastBorrowed = DateTime.Now.AddDays(-55),
                LastReturned = DateTime.Now.AddDays(-45)
            }
        };

        foreach (var book in books)
            lib.AddBook(book);

        return View(lib);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
