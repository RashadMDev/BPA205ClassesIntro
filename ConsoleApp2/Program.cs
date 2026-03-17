namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAcoount account = new BankAcoount()
            {
                Username = "Rashad",
                Pin = 1234,
                CardNumber = "41697388nebilim ne"
            };


            account.Balance = 100;
            account.GetInfo();






            //Book book = new Book("Republic", "Plato")
            //{
            //    price = 15.50m,
            //    pageCount = 400,
            //    publishedYear = -350
            //};
            //book.GetInfo();

            //Book book2 = new Book("Republic", "Plato")
            //{
            //    price = 15.50m,
            //    pageCount = 400,
            //    publishedYear = -350
            //};

            //Book book3 = new Book("Republic", "Plato")
            //{
            //    price = 15.50m,
            //    pageCount = 400,
            //    publishedYear = -350
            //};


            //Book book4 = new Book("Republic", "Plato");

            //Book book5 = new Book();





            //var title = "Republic";
            //string author = "Plato";
            //int publishedYear = -350;
            //decimal price = 15.50m;
            //int pageCount = 400;
            //var book = new
            //{
            //    title = "Republic",
            //    author = "Plato",
            //    publishedYear = -350,
            //    price = 15.50m,
            //    pageCount = 400,
            //    height = true,
            //};

            //book.price = 20;

            //var book2 = new
            //{
            //    title = "Xeyallar",
            //    author = "Kanan aka bpa205",
            //    publishedYear = 2026,
            //    price = -0.50m,
            //    pageCount = 400,
            //    age = "Kanan"
            //};
            //Console.WriteLine(book2);
        }
    }
}
