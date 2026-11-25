using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BankCoursework
{
    [JsonDerivedType(typeof(StandardAccount), typeDiscriminator: "standard")]
    public abstract class BankAccount
    {
        public string AccountNumber { get; set; }
        public string OwnerName { get; set; }
        public decimal Balance { get; set; }
        public List<string> History { get; set; }

        public BankAccount() { History = new List<string>(); }

        public BankAccount(string number, string owner)
        {
            AccountNumber = number;
            OwnerName = owner;
            Balance = 0;
            History = new List<string>();
            History.Add($"[{DateTime.Now}] Счет открыт.");
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new Exception("Сумма должна быть больше нуля.");
            Balance += amount;
            History.Add($"[{DateTime.Now}] Пополнение: +{amount}. Баланс: {Balance}");
        }

        public abstract void Withdraw(decimal amount);

       
        public void Transfer(BankAccount target, decimal amount)
        {
            if (this.AccountNumber == target.AccountNumber)
                throw new Exception("Нельзя перевести на тот же счет.");

            this.Withdraw(amount);
            target.Balance += amount;

            History.Add($"[{DateTime.Now}] Перевод на {target.AccountNumber}: -{amount}");
            target.History.Add($"[{DateTime.Now}] Перевод от {this.AccountNumber}: +{amount}");
        }

       
        public void ShowHistory()
        {
            Console.WriteLine($"\n--- Выписка по счету {AccountNumber} ({OwnerName}) ---");
            if (History.Count == 0) Console.WriteLine("История пуста.");
            foreach (string record in History) Console.WriteLine(record);
        }

        [JsonIgnore]
        public abstract string TypeName { get; }
    }

    
    public class StandardAccount : BankAccount
    {
        public StandardAccount() : base() { }
        public StandardAccount(string num, string owner) : base(num, owner) { }

        public override string TypeName => "Обычный";

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new Exception("Сумма должна быть больше нуля.");
            if (Balance - amount < -500) throw new Exception("Недостаточно средств (лимит -500).");

            Balance -= amount;
            History.Add($"[{DateTime.Now}] Снятие: -{amount}. Баланс: {Balance}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система инициализирована.");
        }
    }
}