using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// ========== 2.1 CUSTOMER INFORMATION: INPUT ==========
Console.Write("Application date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
Console.Write("Full name: ");
string rawName = Console.ReadLine() ?? "";
Console.Write("National ID: ");
string nationalId = (Console.ReadLine() ?? "").Trim();
Console.Write("Email: ");
string rawEmail = Console.ReadLine() ?? "";
Console.Write("Date of birth (DD/MM/YYYY): ");
DateTime birthDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
Console.Write("Employment start date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
Console.Write("Monthly net income: ");
decimal monthlyIncome = decimal.Parse(Console.ReadLine()!);
Console.Write("Monthly living expenses: ");
decimal monthlyExpenses = decimal.Parse(Console.ReadLine()!);
Console.Write("Existing monthly debt payments: ");
decimal existingDebt = decimal.Parse(Console.ReadLine()!);
Console.Write("Requested financing amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine()!);
Console.Write("Financing duration in months: ");
int durationMonths = int.Parse(Console.ReadLine()!);
Console.Write("Annual interest rate (18 means 18%): ");
decimal annualRate = decimal.Parse(Console.ReadLine()!);

// ========== 2.1 CUSTOMER INFORMATION: CLEANING ==========
string fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(rawName.Trim().ToLower());
string email = rawEmail.Trim().ToLower();
string emailProvider = email.Substring(email.IndexOf('@') + 1);

// ========== 2.1 CUSTOMER INFORMATION: VALIDATION ==========
bool idIsDigits = true;
for (int i = 0; i < nationalId.Length; i++)
{
    if (nationalId[i] < '0' || nationalId[i] > '9')
    {
        idIsDigits = false;
    }
}

bool isValid = true;
string errorMessage = "";

if (nationalId.Length != 14 || !idIsDigits)
{
    isValid = false;
    errorMessage = "Error: National identification number must contain exactly 14 digits.";
}
else if (birthDate > applicationDate)
{
    isValid = false;
    errorMessage = "Error: Date of birth cannot be in the future.";
}
else if (employmentStartDate > applicationDate)
{
    isValid = false;
    errorMessage = "Error: Employment start date cannot be in the future.";
}
else if (employmentStartDate < birthDate)
{
    isValid = false;
    errorMessage = "Error: Employment start date cannot be earlier than the date of birth.";
}
else if (monthlyIncome <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly net income must be greater than zero.";
}
else if (monthlyExpenses < 0)
{
    isValid = false;
    errorMessage = "Error: Monthly living expenses cannot be negative.";
}
else if (existingDebt < 0)
{
    isValid = false;
    errorMessage = "Error: Existing monthly debt payments cannot be negative.";
}
else if (requestedAmount <= 0)
{
    isValid = false;
    errorMessage = "Error: Requested financing amount must be greater than zero.";
}
else if (durationMonths <= 0)
{
    isValid = false;
    errorMessage = "Error: Financing duration must be greater than zero.";
}
else if (annualRate < 0)
{
    isValid = false;
    errorMessage = "Error: Annual interest rate cannot be negative.";
}

if (isValid)
{
    // ========== 2.1 CUSTOMER INFORMATION: DERIVED VALUES ==========
    string lastFourDigits = nationalId.Substring(10);
    string maskedNationalId = new string('*', 10) + lastFourDigits;
    string customerReference = "LN-" + applicationDate.ToString("yyyyMMdd") + "-" + lastFourDigits;

    // a year or a month counts only when its day has arrived
    int age = applicationDate.Year - birthDate.Year;
    if (birthDate.AddYears(age) > applicationDate)
    {
        age--;
    }

    int employmentMonths = (applicationDate.Year - employmentStartDate.Year) * 12
        + applicationDate.Month - employmentStartDate.Month;
    if (employmentStartDate.AddMonths(employmentMonths) > applicationDate)
    {
        employmentMonths--;
    }

    // ========== 2.3 PLANS: REDUCING BALANCE INSTALLMENT ==========
    decimal monthlyRate = annualRate / 100m / 12m;
    decimal reducingInstallment;
    if (annualRate == 0)
    {
        reducingInstallment = Math.Round(requestedAmount / durationMonths, 2, MidpointRounding.AwayFromZero);
    }
    else
    {
        decimal growth = 1m;
        for (int month = 1; month <= durationMonths; month++)
        {
            growth *= 1 + monthlyRate;
        }
        reducingInstallment = Math.Round(requestedAmount * monthlyRate * growth / (growth - 1), 2, MidpointRounding.AwayFromZero);
    }

    // ========== 2.3 PLANS: FLAT INTEREST ==========
    decimal flatInterest = Math.Round(requestedAmount * annualRate * durationMonths / 1200m, 2, MidpointRounding.AwayFromZero);
    decimal flatTotal = requestedAmount + flatInterest;
    decimal flatInstallment = Math.Round(flatTotal / durationMonths, 2, MidpointRounding.AwayFromZero);

    // ========== 2.3 / 2.5 PLANS: REDUCING BALANCE SCHEDULE ==========
    decimal openingBalance = requestedAmount;
    decimal reducingInterest = 0m;
    decimal lastPayment = 0m;
    string scheduleText = "";

    for (int month = 1; month <= durationMonths; month++)
    {
        decimal interest = Math.Round(openingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal payment = reducingInstallment;
        if (month == durationMonths)
        {
            payment = openingBalance + interest;
            lastPayment = payment;
        }
        decimal principal = payment - interest;
        decimal closingBalance = openingBalance - principal;
        DateTime dueDate = applicationDate.AddMonths(month);

        scheduleText += $"{month,4}  {dueDate:dd/MM/yyyy}  {openingBalance,16:N2}  {payment,12:N2}  {interest,12:N2}  {principal,12:N2}  {closingBalance,16:N2}\n";

        reducingInterest += interest;
        openingBalance = closingBalance;
    }
    decimal reducingTotal = requestedAmount + reducingInterest;

    decimal installmentDifference = Math.Abs(flatInstallment - reducingInstallment);
    decimal interestDifference = Math.Abs(flatInterest - reducingInterest);
    decimal totalDifference = Math.Abs(flatTotal - reducingTotal);

    string lowerCostPlan = "Both plans cost the same";
    if (flatTotal < reducingTotal)
    {
        lowerCostPlan = "Flat Interest";
    }
    else if (reducingTotal < flatTotal)
    {
        lowerCostPlan = "Reducing Balance";
    }

    // ========== 2.2 FINANCIAL ASSESSMENT ==========
    decimal disposableBefore = monthlyIncome - monthlyExpenses - existingDebt;
    decimal currentDebtRatio = existingDebt / monthlyIncome * 100;
    decimal totalDebtAfter = existingDebt + reducingInstallment;
    decimal updatedDebtRatio = totalDebtAfter / monthlyIncome * 100;
    decimal remainingIncome = monthlyIncome - monthlyExpenses - totalDebtAfter;

    // ========== 2.4 ELIGIBILITY AND RISK ==========
    string rejectionReasons = "";

    if (age < 21 || age > 60)
    {
        rejectionReasons += "  - Customer age must be between 21 and 60 years.\n";
    }
    if (monthlyIncome < 5000m)
    {
        rejectionReasons += "  - Monthly net income must be at least 5,000.00 EGP.\n";
    }
    if (employmentMonths < 6)
    {
        rejectionReasons += "  - Employment duration must be at least 6 completed months.\n";
    }
    if (durationMonths < 6 || durationMonths > 60)
    {
        rejectionReasons += "  - Financing duration must be between 6 and 60 months.\n";
    }
    if (requestedAmount > 500000m)
    {
        rejectionReasons += "  - Requested financing amount must not exceed 500,000.00 EGP.\n";
    }
    if (updatedDebtRatio > 40)
    {
        rejectionReasons += "  - Updated debt-to-income ratio must not exceed 40.00%.\n";
    }
    if (remainingIncome < 2000m)
    {
        rejectionReasons += "  - Remaining monthly income must be at least 2,000.00 EGP.\n";
    }

    bool isApproved = rejectionReasons == "";
    string decision = "REJECTED";
    if (isApproved)
    {
        decision = "APPROVED";
    }

    string riskLevel = "Unacceptable Risk";
    if (updatedDebtRatio <= 20)
    {
        riskLevel = "Low Risk";
    }
    else if (updatedDebtRatio <= 30)
    {
        riskLevel = "Medium Risk";
    }
    else if (updatedDebtRatio <= 40)
    {
        riskLevel = "High Risk";
    }

    // temporary output for story 2.4
    Console.WriteLine($"Risk: {riskLevel}");
    Console.WriteLine($"Decision: {decision}");
    Console.Write(rejectionReasons);
}
else
{
    Console.WriteLine(errorMessage);
}