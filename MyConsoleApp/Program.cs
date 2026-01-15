// See https://aka.ms/new-console-template for more information
var date = DateTime.Now;

Console.WriteLine("Hello, World!");
Console.WriteLine($"The current time is {date:hh:mm}");

DateTime today = date.Date;
DateTime christmas = new DateTime(today.Year, 12, 25);

if (today > christmas)
{
    christmas = new DateTime(today.Year + 1, 12, 25);
}

int daysUntilChristmas = (christmas - today).Days;

Console.WriteLine($"There are {daysUntilChristmas} days until the next Christmas.");