using Transfers;
using TransactionClass;
using System.Collections.Generic;
using System.IO;

namespace BankClass
{
    class BankAccount
    {
        private static int _accountnumber = 0;
        private int _id = 0;
        private float _balance = 0;
        private BankAccountType _type = BankAccountType.Временный;
        private readonly Queue<BankTransaction> _transactions = new Queue<BankTransaction>();
        private bool _disposed = false;
        public BankAccount()
        {
            if (_id == 0) _id = GenerateNewID();
        }
        public BankAccount(float balance)
        {
            if(_id == 0) _id = GenerateNewID();
            _balance = balance;
        }
        public BankAccount(BankAccountType type)
        {
            if (_id == 0) _id = GenerateNewID();
            _type = type;
        }
        public BankAccount(float balance, BankAccountType type)
        {
            if (_id == 0) _id = GenerateNewID();
            _balance = balance;
            _type = type;
        }
        public int GenerateNewID()
        {
            _accountnumber++;
            return _accountnumber;
        }
        public void WithdrewFromBankAccount(float amount)
        {
            if (amount > _balance)
            {
                Console.WriteLine("Недостаточно средств");
            }
            else
            {
                _balance -= amount;
                BankTransaction transaction = new BankTransaction(amount*-1);
                _transactions.Enqueue(transaction);
            }
        }
        public void PutOnBankAccount(float amount)
        {
            _balance += amount;
            BankTransaction transaction = new BankTransaction(amount);
            _transactions.Enqueue(transaction);
        }
        public void Translation(BankAccount sender_bank, float amount)
        {
            sender_bank.WithdrewFromBankAccount(amount);
            PutOnBankAccount(amount);
        }
        public void Dispose()
        {
            if (!_disposed)
            {
                using (var writer = new StreamWriter("transactions.txt"))
                {
                    foreach (BankTransaction transaction in _transactions)
                    {
                        writer.WriteLine($"{transaction.date} {transaction.amount}");
                    }
                } 
                GC.SuppressFinalize(this);
                _disposed = true;
            }
        }
        public void PrintInfo()
        {
            Console.WriteLine($"ID: {_id};\nBalance: {_balance}$;\nType: {_type};");
        }
        public void PrintTransitions()
        {
            foreach (BankTransaction transaction in _transactions)
            {
                Console.WriteLine($"Data:{transaction.date}\tAmount:{transaction.amount}");
            }
        }
    }
}
