double lenght = double.Parse(Console.ReadLine());
double width = double.Parse(Console.ReadLine());
double height = double.Parse(Console.ReadLine());
double usedSpaceInPercent = double.Parse(Console.ReadLine());

double totalSpace = (lenght * width * height) / 1000;

double result = totalSpace - (totalSpace * (usedSpaceInPercent / 100));

Console.WriteLine(result);
