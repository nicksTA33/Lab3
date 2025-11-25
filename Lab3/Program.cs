using BankAccount.tests;
using Lab3;


Console.WriteLine("Set the currency:");
var currencyInput = Console.ReadLine();

Console.WriteLine("Set the initial balance:");
var balanceInput = Console.ReadLine();

if (!Enum.TryParse<Currency>(currencyInput, out var currency))
{
    Console.WriteLine("Invalid currency. Defaulting to USD.");
    currency = Currency.USD;
}

if (!decimal.TryParse(balanceInput, out var balance))
{
    Console.WriteLine("Invalid balance. Defaulting to 0.");
    
}


var acc = new BankAccount.tests.BankAccount(new Money(balance, currency));

var handler = new ConsoleHandler(acc);
handler.Start();

Console.WriteLine("Testing with 100 USD\nReplenish:\n");
acc.Replenish(new Money(100, Currency.USD));
Console.WriteLine($"Total: {acc.Balance.Amount} of {acc.Balance.Currency.ToString()}");
Console.WriteLine("\n");
Console.WriteLine("Withdraw 50 USD:\n");
acc.Withdraw(new Money(50, Currency.USD));
Console.WriteLine($"Total: {acc.Balance.Amount} of {acc.Balance.Currency.ToString()}");








