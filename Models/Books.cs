namespace Acedillo_Library.Models
{
    public class Books
    {
        public object Title { get; internal set; }
        public object Author { get; internal set; }

        public class Book
        {
            public string Title { get; set; }

            public Author Author { get; set; }

            public DateTime? LastBorrowed { get; set; }

            public DateTime? LastReturned { get; set; }

            public Genre BookGenre { get; set; }
        }

      
    }
}

