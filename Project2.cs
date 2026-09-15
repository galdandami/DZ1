Console.WriteLine("Упражнение 3.1. Вид банковского счёта");
AccountType type = AccountType.Savings;
Console.WriteLine($"Вид счёта: {type}");

Console.WriteLine();
Console.WriteLine("Упражнение 3.2. Банковский счёт");
Account account;
account.Number = "40817810099910004444";
account.Type = AccountType.Current;
account.Balance = 15000.5;
Console.WriteLine($"Номер: {account.Number}, тип: {account.Type}, баланс: {account.Balance}");

Console.WriteLine();
Console.WriteLine("Домашнее задание 3.1. Работник и ВУЗ");
Worker worker;
worker.Name = "Иван Иванов";
worker.University = University.KAI;
Console.WriteLine($"Работник: {worker.Name}, ВУЗ: {worker.University}");

enum AccountType { Current, Savings }

enum University { KSU, KAI, KHTI }

struct Account
{
    public string Number;
    public AccountType Type;
    public double Balance;
}

struct Worker
{
    public string Name;
    public University University;
}
