Console.WriteLine("Hello, World!");
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// valiating variables
bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // net sales lgic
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

    //  the report
    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{   
    // the error msg
    Console.WriteLine(errorMessage);
}