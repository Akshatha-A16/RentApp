// variable in C#
// string name ="Akshatha";
// string phNumber = "987654321";
// string flat ="A-224";
// decimal rent = 10000.00m;
// decimal maintenance = 1500.00m;
// decimal totalDue = rent+maintenance;
// bool paid = false;

// Console.WriteLine($"Hi {name} Details: \n PhoneNumber {phNumber} \n flat{flat} \n Rent is{rent} \n Maintance is{maintenance} \n totalDue {totalDue} \n is he paid {paid}");

// Date and Time

DateOnly today = DateOnly.FromDateTime(DateTime.Today);
DateOnly dueDate = new DateOnly(2026,12,5);
int  daysDiff = today.DayNumber - dueDate.DayNumber;
Console.WriteLine($"Status-{daysDiff}");
Console.WriteLine($"Today's Date {DateOnly.FromDateTime(DateTime.Today)} \n dueDate {dueDate}");
DateTime now = DateTime.Now;
Console.WriteLine($"Today's Date with time {now}");
if(today > dueDate)
{
     Console.WriteLine($" late by {Math.Abs(daysDiff)} days ");
}
else if(today == dueDate)
{
    Console.WriteLine($" due today ");
}
else
{
    
     Console.WriteLine($" due in {Math.Abs(daysDiff)} days ");
}