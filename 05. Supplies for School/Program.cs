double pencils = double.Parse(Console.ReadLine()) * 5.80;
double markers = double.Parse(Console.ReadLine()) * 7.20;
double cleaner = double.Parse(Console.ReadLine()) * 1.20;
double discount = double.Parse(Console.ReadLine()) / 100;
double total = pencils + markers + cleaner;
double withDiscount = total * discount;
Console.WriteLine(total - withDiscount);