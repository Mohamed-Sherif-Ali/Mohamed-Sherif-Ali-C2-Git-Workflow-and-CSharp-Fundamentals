// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8_000m;
decimal grossSales = 210_000m;
decimal returnedProducts = 6_000m;
decimal monthlyTarget = 120_000m;


// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal achievementPercentage = (netSales / monthlyTarget) * 100;
    decimal commissionRate;

    if (achievementPercentage >= 150)
    {
        commissionRate = 8m;
    }
    else if (achievementPercentage >= 100)
    {
        commissionRate = 5m;
    }
    else if (achievementPercentage >= 50)
    {
        commissionRate = 2m;
    }
    else
    {
        commissionRate = 0m;
    }

    decimal originalCommission = netSales * commissionRate / 100;

    // ========== REPORT ==========
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else
{
    Console.WriteLine(errorMessage);
}