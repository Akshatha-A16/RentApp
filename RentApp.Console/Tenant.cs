// Tenant: blueprint for one tenant (data + rent rules).
// Rules: 1–5 days late → 2% late fee, more than 5 days → 5%.
public class Tenant
{
    // ---------- Properties ----------
    public Guid Id { get; init; } = Guid.NewGuid();      // unique, set once
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Flat { get; init; }                     // fixed after creation
    public decimal Rent { get; set; }
    public decimal Maintenance { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsPaid { get; private set; }              // change only via MarkAsPaid()
    public DateTime CreatedAt { get; } = DateTime.Now;

    // ---------- Constructor ----------
    public Tenant(string name, string phone, string flat, decimal rent, decimal maintenance, DateOnly dueDate)
    {
        Name = name;
        Phone = phone;
        Flat = flat;
        Rent = rent;
        Maintenance = maintenance;
        DueDate = dueDate;
    }

    // ---------- Methods ----------

    // Rent + maintenance
    public decimal TotalDue()
    {
        return Rent + Maintenance;
    }

    public void MarkAsPaid()
    {
        IsPaid = true;
    }

    // Negative = not due yet, 0 = due today, positive = late
    public int GetDaysLate(DateOnly today)
    {
        return today.DayNumber - DueDate.DayNumber;
    }

    public string GetStatus(DateOnly today)
    {
        if (IsPaid) return "Paid";

        int daysLate = GetDaysLate(today);

        if (daysLate < 0) return $"Due in {Math.Abs(daysLate)} days";
        if (daysLate == 0) return "Due today";
        if (daysLate <= 5) return $"Late by {daysLate} days";
        return $"Overdue by {daysLate} days";
    }

    public decimal GetLateFee(DateOnly today)
    {
        if (IsPaid) return 0;

        int daysLate = GetDaysLate(today);

        if (daysLate <= 0) return 0;
        if (daysLate <= 5) return TotalDue() * 2 / 100;
        return TotalDue() * 5 / 100;
    }
}
