using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class ConsoleHandler
    {
        private BankAccount.tests.BankAccount _bankAccount;

        public ConsoleHandler(BankAccount.tests.BankAccount bankAccount)
        {
            _bankAccount = bankAccount;
        }

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("Choose an operation: 1 - Replenish, 2 - Withdraw, 3 - Interest Accrual, 4 - Check Balance, 5 - Exit");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Enter amount to replenish: ");
                        var rep = Console.ReadLine();
                        _bankAccount.Replenish(new BankAccount.tests.Money(decimal.Parse(rep), _bankAccount.Balance.Currency));
                        break;
                    case "2":
                        Console.Write("Enter amount to withdraw: ");
                        var with = Console.ReadLine();
                        _bankAccount.Withdraw(new BankAccount.tests.Money(decimal.Parse(with), _bankAccount.Balance.Currency));
                        break;
                    case "3":
                        Console.Write("Enter interest rate (%): ");
                        var per = Console.ReadLine();
                        _bankAccount.InterestAccrual((decimal.Parse(per))/100);
                        break;
                    case "4":
                        Console.WriteLine($"Current Balance: {_bankAccount.Balance.Amount} {_bankAccount.Balance.Currency}");
                        break;
                    case "5":
                        return;
                    default:
                        return;
                }
            }
        }
    }
}
