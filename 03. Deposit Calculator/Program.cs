double depoziranaSuma = double.Parse(Console.ReadLine());
double srokDepozitMeseci = double.Parse(Console.ReadLine());
double godishenLihvenProcent = double.Parse(Console.ReadLine());

//сума = депозирана сума + срок на депозита * ((депозирана сума * годишен лихвен процент ) / 12)

double mesechenLihvenProcent = godishenLihvenProcent / 100;
Console.WriteLine(depoziranaSuma + srokDepozitMeseci * ((depoziranaSuma * mesechenLihvenProcent) / 12));