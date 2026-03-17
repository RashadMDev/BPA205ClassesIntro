

namespace ConsoleApp2
{
    internal class Book
    {
        public string title;
        public string author;
        public int publishedYear;
        public decimal price;
        public int pageCount;

        public Book(string title, string author)
        {
            this.title = title;
            this.author = author;
            Console.WriteLine("Parameterized CTOR ise dusdu");
        }

        public Book()
        {
            Console.WriteLine("Parameterless CTOR ise dusdu");
        }



        public void GetInfo()
        {
            Console.WriteLine($"Author: {author}\nTitle: {title}\nPublished: {publishedYear}\nPage Count: {pageCount}\nPrice: {price}");
        }
    }
}
