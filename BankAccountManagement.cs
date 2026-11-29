using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee

{
    public abstract class BankAccountt
    {
        private string accountnumber;
        private decimal balance;


        public BankAccountt(string accountnumber, decimal balance)
        {
            this.accountnumber = accountnumber;
            this.balance = balance;
        }
        public string accountNumber
        {
            get
            {
                return accountnumber;
            }
            set
            {
                accountnumber = value;
            }
        }

        public decimal Balance
        {
            get
            {
                return balance;
            }
            set
            {
                if (value >= 0)
                {
                    balance = value;
                }
                else
                {
                    Console.WriteLine("Balance cant be negative");
                }
            }
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance = Balance + amount;
            }
            else
            {
                Console.WriteLine("Invalid deposit amount");
            }

        }

        public void DisplayBalance()
        {
            Console.WriteLine("Account Number :" + accountNumber);

        }

        public abstract decimal CalculateInterest();
    }

    public class SavingsAccount : BankAccountt
    {
        public override decimal CalculateInterest()
        {
            return 0.05M * Balance;
        }

        public SavingsAccount(string accountnumber, decimal balance) : base(accountnumber, balance)
        {


        }

    }

    public class CurrentAccount : BankAccountt
    {
        public override decimal CalculateInterest()
        {
            return 0.02M * Balance;
        }

        public CurrentAccount(string accountnumber, decimal balance) : base(accountnumber, balance)
        {

        }
    }
    public class BankAccountManagement
    {

        public static void Main(string[] args)
        {
            Console.WriteLine("Enter Account Type");
            string input = Console.ReadLine();

            Console.WriteLine("Enter Account Number:");
            string accountnumber = Console.ReadLine();

            Console.WriteLine("Enter Opening Balance:");
            decimal balance = Convert.ToDecimal(Console.ReadLine());


            Console.WriteLine("Enter Deposit Amount : ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (input == "Savings")
            {
                SavingsAccount s = new SavingsAccount(accountnumber, balance);

                s.DisplayBalance();
                Console.WriteLine("Account Type : " + input);
                s.Deposit(amount);
                Console.WriteLine("Current Balance : " + s.Balance);
                Console.WriteLine("Interest: " + s.CalculateInterest());

            }

            if (input == "Current")
            {
                CurrentAccount c = new CurrentAccount(accountnumber, balance);

                c.DisplayBalance();
                Console.WriteLine("Account Type : " + input);
                c.Deposit(amount);
                Console.WriteLine("Current Balance : " + c.Balance);
                Console.WriteLine("Interest: " + c.CalculateInterest());


            }
        }
    }
}
