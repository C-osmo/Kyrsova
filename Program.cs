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
        static List<BankAccount> accounts = new List<BankAccount>();
        static string fileName = "bank.json";

        static void Main(string[] args)
        {
            LoadData();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Создать счет");
                Console.WriteLine("2. Все счета (сортировка по балансу)");
                Console.WriteLine("3. Пополнить / Снять / Перевести");
                Console.WriteLine("4. Выписка");
                Console.WriteLine("5. Поиск по фамилии");
                Console.WriteLine("0. Сохранить и выйти");
                Console.Write("Выбор: ");

                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1") CreateAccount();
                    else if (choice == "2") ShowAllAccounts();
                    else if (choice == "3") TransactionMenu();
                    else if (choice == "4") StatementMenu();
                    else if (choice == "5") SearchMenu();
                    else if (choice == "0") { SaveData(); break; }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nОШИБКА: {ex.Message}");
                }

                Console.WriteLine("\nНажмите Enter...");
                Console.ReadLine();
            }
        }
        static void CreateAccount()
        {
            Console.Write("Номер счета: ");
            string num = Console.ReadLine();

           
            if (string.IsNullOrWhiteSpace(num))
                throw new Exception("Номер счета не может быть пустым!");

            foreach (var acc in accounts)
                if (acc.AccountNumber == num) throw new Exception("Такой номер уже есть!");

            Console.Write("Владелец: ");
            string owner = Console.ReadLine();

           
            if (string.IsNullOrWhiteSpace(owner))
                throw new Exception("Имя владельца не может быть пустым!");

          
            accounts.Add(new StandardAccount(num, owner));
            Console.WriteLine("Счет создан!");
        }
        static void ShowAllAccounts()
        {
            for (int i = 0; i < accounts.Count; i++)
            {
                for (int j = i + 1; j < accounts.Count; j++)
                {
                    if (accounts[j].Balance > accounts[i].Balance)
                    {
                        var temp = accounts[i];
                        accounts[i] = accounts[j];
                        accounts[j] = temp;
                    }
                }
            }
        }