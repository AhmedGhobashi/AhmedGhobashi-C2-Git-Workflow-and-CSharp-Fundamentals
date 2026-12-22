Console.WriteLine("Hello, World!");
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// bonus
decimal q4Bonus = 3000m;

// Validation
bool isValid = true;
string errorMessage = "";


if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
    //Console.WriteLine(errorMessage);    //just for testing like in my assignment :D
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}

else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // net sales lgic calculation
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / monthlyTarget) * 100m;

    decimal commissionRate;
    if (targetAchievement < 50m){
        commissionRate = 0m;}
    else if (targetAchievement < 100m)
        commissionRate = 0.02m;
    else if (targetAchievement < 150m)
        commissionRate = 0.05m;
    else
        commissionRate = 0.08m;

    decimal originalCommission = netSales * commissionRate;
    // Return policy calculations (Task 4 - Part B)
    decimal returnRate;
    if (grossSales == 0)
    {
        returnRate = 0m; // Avoid division by zero
    }
    else
    {
        returnRate = (returnedProducts / grossSales) * 100m;
    }


    decimal commissionDeduction;
    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 0.50m;
    }
    else
    {
        commissionDeduction = 0m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

    // for feature bonus branch
    decimal performanceBonus=0m;

    if (targetAchievement >= 120m && returnRate <= 10m){
        performanceBonus = originalCommission * 0.20m;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus + q4Bonus;

    //adding the logic of rule 8
    string performanceStatus;
    if (targetAchievement >= 150m)
        performanceStatus = "Outstanding";
    else if (targetAchievement >= 100m)
        performanceStatus = "Target Achieved";
    else if (targetAchievement >= 50m)
        performanceStatus = "Below Target";
    else
        performanceStatus = "Needs Improvement";



    //  Report 
    Console.WriteLine("==================================================");
    Console.WriteLine("          MONTHLY SALES COMMISSION REPORT                    ");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name          : {employeeName}");
    Console.WriteLine($"Basic Salary           : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales            : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products      : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales              : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target         : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement     : {targetAchievement:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Return Rate            : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate        : {commissionRate * 100:0.##}%");
    Console.WriteLine($"Original Commission    : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction   : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission       : {finalCommission:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Performance Bonus      : {performanceBonus:N2} EGP");
    Console.WriteLine("------------ bonus after stash pop up ------------");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($" Final Compensation     : {finalCompensation:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Performance Status     : {performanceStatus}");
    Console.WriteLine("--------------------------------------------------");
}


else
{
    Console.WriteLine(errorMessage);
}


