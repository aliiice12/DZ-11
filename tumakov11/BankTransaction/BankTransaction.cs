namespace tumakov11.BankTransaction
{
    public class BankTransaction
    {
        public DateTime TransactionDate { get; set; }
        public decimal Sum { get; set; }
        public string Description { get; set; }

        public BankTransaction(DateTime date, decimal sum, string description)
        {
            TransactionDate = date;
            Sum = sum;
            Description = description;
        }
    }
}
