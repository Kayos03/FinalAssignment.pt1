Console.WriteLine("Please Write an amount of seconds: ");
int seconds = int.Parse(Console.ReadLine());
double totalDays = (double)seconds / 86400; 

int days = seconds / (24 * 3600); 

seconds %= (24 * 3600); 
int hours = seconds / 3600; 

seconds %= 3600; 
int minutes = seconds / 60;

seconds %= 60; 

Console.WriteLine($"Seconds: {seconds}");
Console.WriteLine($"Minutes: {minutes}");
Console.WriteLine($"Hours: {hours}");
Console.WriteLine($"Days: {days}");

Console.WriteLine($"{days}.{hours}:{minutes}:{seconds}");

Console.WriteLine($"In total that's {totalDays} days.");