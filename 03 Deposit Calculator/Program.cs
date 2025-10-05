//сума = депозирана сума + срок на депозита * ((депозирана сума * годишен лихвен процент ) / 12)

double depositedSum = double.Parse(Console.ReadLine());

double months = double.Parse(Console.ReadLine());

double interest = double.Parse(Console.ReadLine());



double sum = depositedSum + months * ((depositedSum * (interest/100)) / 12);

Console.WriteLine(sum);