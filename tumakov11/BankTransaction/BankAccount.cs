using System.Diagnostics;

namespace tumakov11.BankTransaction
{
    public class BankAccount
    {
        private readonly List<BankTransaction> _transactions = new(); //13.2

        public string AccountNumber { get; }
        public string TypeOfAccount { get; }
        public string Holder { get; set; }
        public decimal Balance { get; set; }
        public BankAccount(string accountNumber, string typeOfAccount, string holder, decimal balance)
        {
            AccountNumber = accountNumber;
            TypeOfAccount = typeOfAccount;
            Holder = holder;
            Balance = balance;
        }
        public bool Transfer(BankAccount targetAccount, decimal sum)
        {
            if (this.Balance >= sum && sum > 0)
            {
                this.Balance -= sum;
                targetAccount.Balance += sum;
                Console.WriteLine($"Перевод выполнен: {sum} рублей переведено на счет {targetAccount.AccountNumber}.");
                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно средств для перевода или некорректная сумма");
                return false;
            }
        }

        //13.2
        public BankTransaction this[int index]
        {
            get
            {
                if (index >= 0 && index < _transactions.Count)
                {
                    return _transactions[index];
                }
                else
                {
                    throw new IndexOutOfRangeException("Индекс выходит за границы допустимого диапазона");
                }
            }
        }
        public void AddTransaction(BankTransaction transaction)
        {
            _transactions.Add(transaction);
        }
        //14.1
        [Conditional("DEBUG_ACCOUNT")] // при отсутствии символа условной компиляции вызов  следует игнорировать
        public void DumpToScreen()
        {
            Console.WriteLine($"Номер счёта: {AccountNumber}");
            Console.WriteLine($"Тип счёта: {TypeOfAccount}");
            Console.WriteLine($"Владелец: {Holder}");
            Console.WriteLine($"Баланс: {Balance} руб");
        }

    }
}
