// Program.cs: entry point. The app starts running here.
// Old practice (Day 1–4) is saved in D:\BackendApp\practice\Day1-4-Program.cs

DateOnly today = DateOnly.FromDateTime(DateTime.Today);

/* ---------------- Day 5: List ---------------- */
// List: a collection of items of the same type, in order; can grow or shrink.

List<Tenant> tenants = new List<Tenant>();

tenants.Add(new Tenant("Akshatha", "9876543210", "A-16", 10000m, 2000m, new DateOnly(2026, 12, 15)));
tenants.Add(new Tenant("Ravi", "9123456780", "B-101", 12000m, 1500m, new DateOnly(2026, 11, 25)));
tenants.Add(new Tenant("Priya", "9988776655", "C-302", 8000m, 1000m, new DateOnly(2026, 12, 20)));
tenants.Add(new Tenant("Kiran", "9000011111", "D-410", 9000m, 1000m, new DateOnly(2026, 12, 11)));
tenants.Add(new Tenant("Meena", "9111122222", "E-115", 11000m, 1500m, new DateOnly(2026, 12, 1)));

tenants[1].MarkAsPaid();   // Ravi has paid

decimal totalFees = 0m;

foreach (Tenant t in tenants)
{
    Console.WriteLine($"{t.Name} | {t.Flat} | {t.GetStatus(today)} | Fee: {t.GetLateFee(today):N2}");
    totalFees += t.GetLateFee(today);
}

Console.WriteLine("--------------------------------");
Console.WriteLine($"Total tenants: {tenants.Count}");
Console.WriteLine($"Total late fees: {totalFees:N2}");

/* ---------------- Day 6: LINQ ---------------- */
// Your practice goes here (no loops, only LINQ):
// 1. Total rent expected (Sum)
// 2. Number of unpaid tenants (Count)
// 3. Total late fees (Sum + GetLateFee)
// 4. Highest rent (Max)
// 5. Is anyone overdue more than 5 days? (Any)
// 6. Find tenant in flat "E-115" (FirstOrDefault)
// 7. Unpaid names, most late first (Where + OrderByDescending + Select)
