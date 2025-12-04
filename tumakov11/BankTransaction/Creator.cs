namespace tumakov11.BankTransaction
{
    public class Creator
    {
        private static readonly Dictionary<string, BankAccount> accounts = new Dictionary<string, BankAccount>();

        public static BankAccount CreateAccount(string accountType, string holder, decimal initialBalance)
        {
            string uniqueId = Guid.NewGuid().ToString();
            BankAccount account = new BankAccount(uniqueId, accountType, holder, initialBalance);
            accounts.Add(uniqueId, account);
            return account;
        }

        public static bool RemoveAccount(string accountNumber)
        {
            return accounts.Remove(accountNumber);
        }
    }
}
