double yearlyFee = double.Parse(Console.ReadLine());

double trainers = yearlyFee * 0.60;

double kit = trainers * 0.80;

double ball = kit * 0.25;

double accessories = ball * 0.20;



double expences = yearlyFee + trainers + ball + accessories + kit;

Console.WriteLine(expences);