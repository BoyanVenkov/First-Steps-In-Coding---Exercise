//• Пакет химикали - 5.80 лв.
//• Пакет маркери - 7.20 лв.
//• Препарат - 1.20 лв (за литър)

double pencils = double.Parse(Console.ReadLine());
double markers = double.Parse(Console.ReadLine());
double detergent = double.Parse(Console.ReadLine());
double percentDiscount = double.Parse(Console.ReadLine());

double sum =(pencils * 5.80) + (markers * 7.20) + (detergent * 1.20);
double discount = percentDiscount / 100;
Console.WriteLine(sum - (sum * discount));