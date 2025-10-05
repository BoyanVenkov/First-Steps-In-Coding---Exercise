// input data

using System.Numerics;

double nailon = double.Parse(Console.ReadLine()) * 1.50;

double paint = double.Parse(Console.ReadLine()) * 14.50;

double thinner = double.Parse(Console.ReadLine()) * 5.00;

double hoursWork = double.Parse(Console.ReadLine());

// calculations
double totalNailon = nailon + 2 *1.5;
double totalPaint = paint + (paint * 0.10);

double materialsCost = totalNailon + totalPaint + thinner + 0.40;

double workCost = (materialsCost * 0.30) * hoursWork;

Console.WriteLine(materialsCost + workCost);