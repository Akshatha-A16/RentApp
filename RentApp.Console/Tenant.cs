public class Tenant
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Flat { get; init; }
    public decimal Rent { get; set; }
    public decimal Maintenance { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsPaid { get; private set; }

    public DateTime CreatedAt { get; } = DateTime.Now;

    // name, phone, flat, rent, maintenance, dueDate
    public Tenant(string name, string phone, string flat, decimal rent, decimal maintenance, DateOnly dueDate)
    {
        Name = name;
        Phone = phone;
        Flat = flat;
        Rent = rent;
        Maintenance = maintenance;
        DueDate = dueDate;
    }

    // total due method
    public decimal TotalDue()
    {
        return Rent + Maintenance;
    }

    // markAsPaid
    public void MarkAsPaid()
    {
        IsPaid = true;
    }

    public int GetDaysLate(DateOnly today)
    {
        return today.DayNumber - DueDate.DayNumber;
    }
}
