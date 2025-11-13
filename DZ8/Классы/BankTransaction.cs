namespace TransactionClass
{
    class BankTransaction
    {
        public DateTime date {get; }
        public float amount {get; }
        public BankTransaction(float amount)
        {
            date = DateTime.Now;
            this.amount = amount;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Data:{date}\tAmount:{amount}");
        }
    }
}
