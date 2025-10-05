
double chicken = double.Parse(Console.ReadLine());
double fish = double.Parse(Console.ReadLine());
double veggie = double.Parse(Console.ReadLine());

double menuPrice = (chicken * 10.35) + (fish * 12.40) + (veggie * 8.15);
double desertPrice = menuPrice * 0.20;
double totalCost = menuPrice + desertPrice + 2.50;

Console.WriteLine(totalCost);