// ========== ATM DATA ==========
const string correctPin = "1234";
decimal balance = 15000m;
decimal openingBalance = balance;

// ========== 1.1 AUTHENTICATION ==========
int attemptsLeft = 3;
bool authenticated = false;

while (!authenticated && attemptsLeft > 0)
{
    Console.Write("Enter PIN: ");
    string? pin = Console.ReadLine();

    if (pin == correctPin)
    {
        authenticated = true;
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
    }
}

if (!authenticated)
{
    Console.WriteLine("Too many wrong attempts. Access blocked.");
    return;
}

// ========== 1.2 MENU ==========
bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance  2. Withdraw Cash  3. Deposit Cash  4. Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.WriteLine($"Balance: {balance:N2} EGP");
    }
    else if (choice == "2")
    {
        Console.WriteLine("Withdrawal is not available yet.");
    }
    else if (choice == "3")
    {
        Console.WriteLine("Deposit is not available yet.");
    }
    else if (choice == "4")
    {
        running = false;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please enter 1, 2, 3 or 4.");
    }
}