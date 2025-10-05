double sqMetrNailon = double.Parse(Console.ReadLine());
double paintLtrs = double.Parse(Console.ReadLine());
double thinner = double.Parse(Console.ReadLine());
double hoursWork = double.Parse(Console.ReadLine());

double nailonPrice = (sqMetrNailon + 2) * 1.50;
double paintPrice = (paintLtrs + (paintLtrs * 0.10)) * 14.50;
double thinnerPrice = thinner * 5;

double materialCost = nailonPrice + paintPrice + 0.40 + thinnerPrice;

double priceWorkersPerHour = materialCost * 0.30;
double totalCost = priceWorkersPerHour * hoursWork + materialCost;
Console.WriteLine(totalCost);