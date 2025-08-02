namespace Acedillo_Library.Models
{
    public class Users
    {
        public string Name { get; set; }

        public Books[] BorrowedBooks { get; set; }

        public Users()
        {
            BorrowedBooks = new Books[0];
        }

        public void BorrowBook(Books book)
        {
            var tempList = BorrowedBooks.ToList();
            tempList.Add(book);
            BorrowedBooks = tempList.ToArray();
        }
    }


}