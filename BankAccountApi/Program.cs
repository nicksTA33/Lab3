using Lab3;
using BankAccount.tests;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddControllers();


builder.Services.AddSingleton<BankAccount.tests.BankAccount>(o =>
{
    
    return new BankAccount.tests.BankAccount(new Money(1000m, Currency.USD));
});

var app = builder.Build();


app.MapControllers();
app.Run();





