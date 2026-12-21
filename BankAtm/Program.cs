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
decimal maxDeposit = 20000m;
decimal totalWithdrawn = 0m;
decimal totalDeposited = 0m;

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
        Console.Write("How many banknotes do you want to deposit? ");
        string? countText = Console.ReadLine();

        if (!int.TryParse(countText, out int noteCount) || noteCount <= 0)
        {
            Console.WriteLine("Invalid number of banknotes. No deposit was made.");
        }
        else
        {
            decimal depositTotal = 0m;
            int accepted200 = 0;
            int accepted100 = 0;

            for (int i = 1; i <= noteCount; i++)
            {
                Console.Write($"Banknote {i}: ");
                string? noteText = Console.ReadLine();

                if (!decimal.TryParse(noteText, out decimal noteValue) || (noteValue != 100m && noteValue != 200m))
                {
                    Console.WriteLine("Rejected: only 100 and 200 EGP are accepted.");
                }
                else if (depositTotal + noteValue > maxDeposit)
                {
                    Console.WriteLine("Deposit limit reached. No more banknotes will be taken.");
                    break;
                }
                else
                {
                    depositTotal += noteValue;
                    if (noteValue == 200m)
                    {
                        accepted200++;
                    }
                    else
                    {
                        accepted100++;
                    }
                }
            }

            if (depositTotal > 0)
            {
                balance += depositTotal;
                totalDeposited += depositTotal;
                notes200 += accepted200;
                notes100 += accepted100;
                Console.WriteLine($"Deposit accepted: {depositTotal:N2} EGP");
            }
            else
            {
                Console.WriteLine("No deposit was made.");
            }
        }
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

// ========== 1.5 SESSION SUMMARY ==========
string balanceStatus = "Unchanged";
if (balance > openingBalance)
{
    balanceStatus = "Increased";
}
else if (balance < openingBalance)
{
    balanceStatus = "Decreased";
}

Console.WriteLine();
Console.WriteLine("===== SESSION SUMMARY =====");
Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
Console.WriteLine($"Final balance   : {balance:N2} EGP");
Console.WriteLine($"Balance status  : {balanceStatus}");