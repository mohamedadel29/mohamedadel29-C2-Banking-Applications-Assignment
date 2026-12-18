// ========== ATM DATA ==========
const string correctPin = "1234";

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

Console.WriteLine("PIN accepted. Welcome!");