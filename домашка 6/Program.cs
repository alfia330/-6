// Упражнение 7.1 - 7.3
enum BankAccountType { Savings, Checking, Deposit }

class BankAccount
{
    private static int _counter = 0;       // 7.2: статический счетчик
    private readonly int _number;          // 7.2: номер генерируется сам
    private decimal _balance;
    private BankAccountType _type;

    public BankAccount(BankAccountType type, decimal balance = 0)
    {
        _number = ++_counter;              // 7.2: уникальный номер
        _type = type;
        _balance = balance;
    }

    public int Number => _number;
    public decimal Balance => _balance;
    public BankAccountType Type => _type;

    public void SetType(BankAccountType type) => _type = type;

    // 7.3: снять со счета
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > _balance) return false;
        _balance -= amount;
        return true;
    }

    // 7.3: положить на счет
    public void Deposit(decimal amount)
    {
        if (amount > 0) _balance += amount;
    }

    public override string ToString() =>
        $"Счет №{_number}, тип: {_type}, баланс: {_balance}";
}

class Program
{
    static void Main()
    {
        var acc1 = new BankAccount(BankAccountType.Savings, 1000);
        var acc2 = new BankAccount(BankAccountType.Checking);

        Console.WriteLine(acc1);
        Console.WriteLine(acc2);

        acc1.Deposit(500);
        Console.WriteLine($"После пополнения: {acc1}");

        Console.WriteLine(acc1.Withdraw(2000)
            ? $"Снято 2000. {acc1}"
            : "Недостаточно средств");

        Console.WriteLine(acc1.Withdraw(300)
            ? $"Снято 300. {acc1}"
            : "Недостаточно средств");
    }
}