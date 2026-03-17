

namespace ConsoleApp2
{
    internal class BankAcoount
    {
        public string Username { get; set; }
        public int Pin { get; set; }
        private decimal _balance;
        public decimal Balance
        {
            get { return _balance; }
            set
            {
                if (value >= 0)
                {
                    _balance = value;
                }
                else
                {
                    Console.WriteLine("Balance cannot be negative");
                }
            }
        }
        public string CardNumber { get; set; }
        //public string userName;
        //public int pin;
        //private decimal _balance;
        //public string cardNumber;


        //Getter method
        //public decimal GetBalance()
        //{
        //    return _balance;
        //}

        //Setter method
        //public void SetBalance(decimal amount)
        //{
        //    if (amount >= 0)
        //    {
        //        _balance = amount;
        //    }
        //    else Console.WriteLine("Balance cannot be negative");
        //}

        public void GetInfo()
        {
            Console.WriteLine($"User name: {Username}\nPin: {Pin}\nBalance: {Balance}\nCard Number: {CardNumber}");
        }
    }
}
