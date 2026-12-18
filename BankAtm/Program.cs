// ========== ATM DATA ==========
const string correctPin = "1234";
decimal balance = 15000m;
decimal openingBalance = balance;
decimal dailyLimit = 10000m;
decimal dailyWithdrawn = 0m;
decimal minWithdrawal = 100m;
decimal maxWithdrawal = 5000m;
int notes200 = 20;
int notes100 = 30;
decimal totalWithdrawn = 0m;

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
        Console.Write("Amount to withdraw: ");
        string? amountText = Console.ReadLine();
        decimal remainingDaily = dailyLimit - dailyWithdrawn;

        if (!decimal.TryParse(amountText, out decimal amount))
        {
            Console.WriteLine("Rejected: please enter a valid number.");
        }
        else if (amount < minWithdrawal)
        {
            Console.WriteLine("Rejected: the minimum withdrawal is 100.00 EGP.");
        }
        else if (amount > maxWithdrawal)
        {
            Console.WriteLine("Rejected: the maximum per withdrawal is 5,000.00 EGP.");
        }
        else if (amount % 100 != 0)
        {
            Console.WriteLine("Rejected: the amount must be a multiple of 100.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Rejected: not enough balance.");
        }
        else if (amount > remainingDaily)
        {
            Console.WriteLine($"Rejected: daily limit exceeded. Remaining today: {remainingDaily:N2} EGP.");
        }
        else
        {
            // use 200s first, then 100s
            int used200 = (int)(amount / 200);
            if (used200 > notes200)
            {
                used200 = notes200;
            }
            int used100 = (int)((amount - used200 * 200) / 100);

            if (used100 > notes100)
            {
                Console.WriteLine("Rejected: the ATM cannot give this exact amount with the banknotes it has.");
            }
            else
            {
                notes200 -= used200;
                notes100 -= used100;
                balance -= amount;
                dailyWithdrawn += amount;
                totalWithdrawn += amount;
                Console.WriteLine($"Take: {used200} x 200, {used100} x 100");
            }
        }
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