using System;

namespace ValidationAndBankDemo
{
    // davaleba 1
    public class Human
    {
        private string firstName;
        private string lastName;
        private byte age;
        private string personalNumber;
        private string phoneNumber;
        private string email;

        public string FirstName
        {
            get => firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Saxeli savaldebuloa!");
                if (value.Length > 50)
                    throw new ArgumentException("Saxeli ar unda agematebodes 50 simbolos!");
                firstName = value;
            }
        }

        public string LastName
        {
            get => lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Gvari savaldebuloa!");
                if (value.Length > 50)
                    throw new ArgumentException("Gvari ar unda agematebodes 50 simbolos!");
                lastName = value;
            }
        }

        public byte Age
        {
            get => age;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Asaki unda iyos dadebiti ricxvi!");
                age = value;
            }
        }

        public string PersonalNumber
        {
            get => personalNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Piradi nomeri savaldebuloa!");
                if (value.Length != 11)
                    throw new ArgumentException("Piradi nomeri unda shedghebodes zusti 11 nishnisgan!");
                personalNumber = value;
            }
        }

        public string PhoneNumber
        {
            get => phoneNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telefonis nomeri savaldebuloa!");
                if (value.Length != 9)
                    throw new ArgumentException("Telefonis nomeri unda shedghebodes zusti 9 nishnisgan!");
                phoneNumber = value;
            }
        }

        public string Email
        {
            get => email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El.fosta savaldebuloa!");
                if (!value.Contains("@"))
                    throw new ArgumentException("El.fosta unda sheicavdes '@' simbolos!");
                if (value.StartsWith("@") || value.EndsWith("@"))
                    throw new ArgumentException("El.fosta ver daitskheba an ver dasruldeba '@'-it!");
                if (value.Contains(".@"))
                    throw new ArgumentException("'.' ar unda idges '@'-is win!");
                email = value;
            }
        }

        public Human(string firstName, string lastName, byte age, string personalNumber, string phoneNumber, string email)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            PersonalNumber = personalNumber;
            PhoneNumber = phoneNumber;
            Email = email;
        }

        public void DisplayInfoInConsole()
        {
            Console.WriteLine($"{FirstName} {LastName}, {Age} wlis, Piradi nomeri: {PersonalNumber}, Tel: {PhoneNumber}, El.fosta: {Email}");
        }
    }

    // davaleba 2
    public class Account
    {
        private string accountNumber;
        private string currency;
        private decimal balance;

        public string AccountNumber
        {
            get => accountNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Angarishis nomeri savaldebuloa!");
                if (value.Length != 22)
                    throw new ArgumentException("Angarishis nomeri unda shedghebodes zusti 22 simbolosgan!");
                accountNumber = value;
            }
        }

        public string Currency
        {
            get => currency;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Valuta savaldebuloa!");
                if (value.Length != 3)
                    throw new ArgumentException("Valuta unda shedghebodes 3 asosgan!");
                currency = value.ToUpper();
            }
        }

        public decimal Balance
        {
            get => balance;
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Balansi ver ikneba uarqopiti!");
                balance = value;
            }
        }

        public Account(string accountNumber, string currency, decimal balance = 0)
        {
            AccountNumber = accountNumber;
            Currency = currency;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Shevsebis tanxa unda iyos dadebiti!");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Ganagdebis tanxa unda iyos dadebiti!");
            if (amount > Balance)
                throw new InvalidOperationException("Balansze arasakmarisi tanxaa!");
            Balance -= amount;
        }

        public void Transfer(Account target, decimal amount)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target), "Mimghebi angarishi ar unda iyos carieli!");
            if (Currency != target.Currency)
                throw new InvalidOperationException("Gadaricxvisas valuta unda emtxveodes!");
            Withdraw(amount);
            target.Deposit(amount);
        }

        public void DisplayAccount()
        {
            Console.WriteLine($"Angarishi: {AccountNumber}, Valuta: {Currency}, Balansi: {Balance}");
        }
    }

    public class Client
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PersonalNumber { get; set; }
        public Account Account { get; set; }

        public Client(string firstName, string lastName, string personalNumber, Account account)
        {
            if (personalNumber.Length != 11)
                throw new ArgumentException("Piradi nomeri unda shedghebodes 11 nishnisgan!");
            FirstName = firstName;
            LastName = lastName;
            PersonalNumber = personalNumber;
            Account = account;
        }

        public void DisplayClient()
        {
            Console.WriteLine($"{FirstName} {LastName} ({PersonalNumber})");
            Account.DisplayAccount();
        }
    }

   
    class Program
    {
        static void Main()
        {
            try
            {
                
                Human human = new Human("Nika", "Beridze", 25, "12345678901", "555123456", "nika@example.com");
                human.DisplayInfoInConsole();

                
                Account acc1 = new Account("GE29TB1234567890123456", "GEL", 500);
                Account acc2 = new Account("GE41TB6543210987654321", "GEL", 200);

                
                Client client1 = new Client("Nika", "Beridze", "12345678901", acc1);
                Client client2 = new Client("Lika", "Gogoladze", "10987654321", acc2);

                Console.WriteLine("\n--- Gadaricxvamde ---");
                client1.DisplayClient();
                client2.DisplayClient();

                
                client1.Account.Deposit(300);   
                client2.Account.Withdraw(50);      
                client1.Account.Transfer(client2.Account, 200);  

                Console.WriteLine("\n--- Operaciebis shemdeg ---");
                client1.DisplayClient();
                client2.DisplayClient();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Shecdoma: {ex.Message}");
            }
        }
    }
}
