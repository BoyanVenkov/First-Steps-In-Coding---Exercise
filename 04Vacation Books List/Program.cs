
int numPages = int.Parse(Console.ReadLine());

int pagesPerHour = int.Parse(Console.ReadLine());

int daysReq = int.Parse(Console.ReadLine());


int pagesPerDay = numPages / pagesPerHour;


int reqDays = pagesPerDay / daysReq;

Console.WriteLine(Math.Abs(reqDays));
