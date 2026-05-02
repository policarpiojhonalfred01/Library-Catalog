using System;

namespace LibraryCatalog.Models
{
    internal class Book
    {
        private string isbn;
        private string title;
        private string author;
        private int year;
        private int copies;

        public Book() { }

        public Book(string isbn, string title)
        {
            this.isbn = isbn;
            this.title = title;
        }

        public Book(string isbn, string title, string author, int year, int copies)
        {
            this.isbn = isbn;
            this.title = title;
            this.author = author;
            this.year = year;
            this.copies = copies;
        }

        public string GetDetails()
        {
            return $"ISBN: {isbn}\r\nTitle: {title}\r\nAuthor: {author}\r\nYear: {year}\r\nCopies Available: {copies}";
        }

        public void BorrowCopy()
        {
            if (copies > 0) copies--;
        }

        public void ReturnCopy()
        {
            copies++;
        }

        public override string ToString()
        {
            return $"{title} — {isbn}";
        }
    }
}
