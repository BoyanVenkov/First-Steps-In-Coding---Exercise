int pageBook = int.Parse(Console.ReadLine());
int pageHour = int.Parse(Console.ReadLine());
int days = int.Parse(Console.ReadLine());

int hoursPerBook = pageBook / pageHour;
int horsPerDay = hoursPerBook / days;
Console.WriteLine(horsPerDay);