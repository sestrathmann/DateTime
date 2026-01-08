// See https://aka.ms/new-console-template for more information

//creating a DateTime object and displaying current date and time
DateTime date = DateTime.Now;
Console.WriteLine("Current Date/Time");
Console.WriteLine(date);

// Taking number of days as input from user
Console.WriteLine("Please enter a number");
int number = Convert.ToInt32(Console.ReadLine());

// Adding number of days to current date
DateTime newDate = date.AddHours(number);
Console.WriteLine(newDate);


