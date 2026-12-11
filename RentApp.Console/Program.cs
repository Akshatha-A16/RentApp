/* variable in C#  Day1   */
// string name ="Akshatha";
// string phNumber = "987654321";
// string flat ="A-224";
// decimal rent = 10000.00m;
// decimal maintenance = 1500.00m;
// decimal totalDue = rent+maintenance;
// bool paid = false;

// Console.WriteLine($"Hi {name} Details: \n PhoneNumber {phNumber} \n flat{flat} \n Rent is{rent} \n Maintance is{maintenance} \n totalDue {totalDue} \n is he paid {paid}");

/*----------- Date and Time Day1 -------------------------------*/

// DateOnly today = DateOnly.FromDateTime(DateTime.Today);
// DateOnly dueDate = new DateOnly(2026,12,5);
// int  daysDiff = today.DayNumber - dueDate.DayNumber;
// Console.WriteLine($"Status-{daysDiff}");
// Console.WriteLine($"Today's Date {DateOnly.FromDateTime(DateTime.Today)} \n dueDate {dueDate}");
// DateTime now = DateTime.Now;
// Console.WriteLine($"Today's Date with time {now}");
// if(today > dueDate)
// {
//      Console.WriteLine($" late by {Math.Abs(daysDiff)} days ");
// }
// else if(today == dueDate)
// {
//     Console.WriteLine($" due today ");
// }
// else
// {

//      Console.WriteLine($" due in {Math.Abs(daysDiff)} days ");
// }


/*--------------------------- Day2 refresh Day1 ------------------------------------*/
// OUtput needed:
// Tenant: Akshatha
// Flat: A-224
// Total Due: 11,500.00
// Status: Overdue by 8 days
// Late Fee: 575.00
// Total to Pay: 12,075.00

// string Tenant = "Akshatha";
// string Flat = "A-224";
// decimal Rent = 10000.00m;
// decimal Maintenance = 1500.00m;
// decimal TotalDue = Rent + Maintenance;
// bool isPaid = false;
// string status = "paid";
// DateOnly Today = DateOnly.FromDateTime(DateTime.Today);
// DateOnly DueDate = new DateOnly(2026, 11, 25);
// int DayLeft = DueDate.DayNumber - Today.DayNumber;
// // decimal LateFee = TotalDue * 0.1m;
// Console.WriteLine($"Tenant: {Tenant} \n Flat: {Flat} \n Total Due: {TotalDue} \n  ");
// if (isPaid)
// {
//     status = "paid";
// }
// else
// {
//     if (Today > DueDate)
//     {
//         if (DayLeft <= 5)
//         {
//             Console.WriteLine($"Overdue  : {Math.Abs(DayLeft)} days");
//             Console.WriteLine($"Late Fees  : {TotalDue * 0.05m} ");
//             Console.WriteLine($"Total  : {TotalDue + TotalDue * 0.05m} ");
//             status = "unpaid";
//         }
//         else
//         {
//             Console.WriteLine($"Overdue  : {DayLeft} days");
//             Console.WriteLine($"Late Fees  : {TotalDue * 0.05m} ");
//             Console.WriteLine($"Total  : {TotalDue + TotalDue * 0.05m} ");
//             status = "unpaid";
//         }

//     }
//     else if (Today == DueDate)
//     {
//         Console.WriteLine($"Due Today : {Today}");
//         status = "unpaid";
//     }
//     else
//     {
//         Console.WriteLine($" Due in   : {DayLeft} days");

//         status = "unpaid";

//     }

// }

/* ----------------Day 3 methods ----------------------*/

//methods are reusable blocks //

// decimal  CalculateLateFee(decimal totalDue , int daysLate)
// {
//     if(daysLate <=0)
//     {
//      return 0;
//     }
//     else if(daysLate <=5)
//     {
//          return totalDue * 2/100 ;
//     }
//     else
//     {
//          return totalDue * 5/100 ;
//     }

// }

// decimal ltFee = CalculateLateFee(1000,0);
// Console.WriteLine($"{ltFee}");



// int GetDaysLate(DateOnly today , DateOnly dueDate)
// {
//     int dayLate = today.DayNumber - dueDate.DayNumber;
//     if(dayLate < 0)
//     {
       
//         return today.DayNumber - dueDate.DayNumber;
//     }
//     else if(today == dueDate)
//     {
        
//         return 0;
//     }
//     else
//     {
        
//         return today.DayNumber - dueDate.DayNumber;
//     }
    
// }
//  int days = GetDaysLate(new DateOnly(2026,12,4) , new DateOnly(2026,12,1));
// Console.WriteLine(days > 0 ? $"Over due by {Math.Abs(days)} days" : $" due in {Math.Abs(days)} days");

//  string  GetStatus(int daysLate , bool isPaid)
//  {
//     if(isPaid) return "Paid";
//    if(daysLate < 0 ) return  $"due in {daysLate} days";
   
//     return $"Overdue by {daysLate} days";   
//  }
    
//    Console.WriteLine($"status {GetStatus(0, true)}");

/* ------------- Day 4 Class and Objects ----------------*/
//  Tenant t = new Tenant("akshatha" , "A-16" ,10000m);
//  Console.WriteLine(t.Name);
// class Tenant
// {    // properties are Pascalcase ex: Name ,DueDate
//     // constructor parameters camelcase ex: dueDate
//     public string  Name { get; set;}
//     public string Flat { get; set;}
//     public decimal Rent {get; set;}
     
//      // constructor
//      public Tenant(string name, string flat , decimal rent)
//     {
//         Name = name;
//         Flat = flat;
//         Rent = rent;

//     }
   
// }
 
//  Tenant2 t = new Tenant2();
//  t.GetTotalDue();
//     public class Tenant2
// {
//     public decimal Rent{get; set;}
//     public decimal Maitaince {get;set;}

//     public decimal GetTotalDue()
//     {
//         return Rent + Maitaince;
//     }
// }

// /* ------------- Day 4 Tenant class (Tenant.cs) ----------------*/
// Tenant t = new Tenant("Akshatha", "9876543210", "A-16", 10000m, 2000m, new DateOnly(2026, 12, 15));
// Console.WriteLine($"{t.Name} | {t.Flat} | {t.Phone} | {t.DueDate} | {t.Rent} | {t.Maintenance} | {t.IsPaid}");
// t.MarkAsPaid();
// Console.WriteLine($"{t.IsPaid}");
// int daysLate = t.GetDaysLate(DateOnly.FromDateTime(DateTime.Today));
// Console.WriteLine($"{daysLate}");

/*----------------- Day 5 List -------------------------*/
// List : is collection of items of same type in order can groww or shrink.
List<Tenant> tenants = new List<Tenant>();
 tenants.Add(new Tenant("Akshatha", "9876543210", "A-16", 10000m, 2000m, new DateOnly(2026, 12, 15)));
tenants.Add(new Tenant("Ravi", "9123456780", "B-101", 12000m, 1500m, new DateOnly(2026, 11, 25)));
  foreach( Tenant t in tenants)
{
    Console.WriteLine($"Tenant name-{t.Name}");
}