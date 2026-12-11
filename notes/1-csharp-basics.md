# 1. C# Basics

## Data Types

| Type | Stores | Real-time use |
|---|---|---|
| `string` | Text | Username, tenant name, phone number, flat no., address |
| `char` | One character | Block letter (A, B), gender code (M/F) |
| `int` | Whole number | Age, number of flats, lease months, floor no. |
| `long` | Very big whole number | Bank transaction ID, large record IDs |
| `decimal` | Exact decimal | Rent, deposit, late fee, salary, any money |
| `double` | Approx decimal | Occupancy %, distance, ratings |
| `float` | Less precise decimal | Temperature, sensor values |
| `bool` | True / False | isPaid, isActive, isOccupied |
| `DateOnly` | Date only | Rent due date, lease start/end, birth date |
| `DateTime` | Date + time | Payment time, login time, created at |
| `TimeOnly` | Time only | Reminder time, office opening time |
| `Guid` | Unique ID | Tenant ID, payment ID |
| `var` | Any type (compiler decides) | Short local variables: `var total = rent + fee;` |
| `type?` | Value or empty (null) | Email (optional), leaving date (not decided yet) |


# 2  c# Basics Day2

## Dates

| Code | What it does | Example |
|---|---|---|
| `new DateOnly(y, m, d)` | Create a date | `new DateOnly(2026, 12, 5)` |
| `DateOnly.FromDateTime(DateTime.Today)` | Today's date | Current day |
| `DateTime.Now` | Date + current time | Payment time |
| `date.AddDays(n)` / `AddMonths(n)` | Add/subtract | Next due date, reminder date |
| `a.DayNumber - b.DayNumber` | Days between dates | Days late |
| `{date:dd-MM-yyyy}` | Format date | 05-12-2026 |
| `Math.Abs(x)` | Remove minus sign | -2 → 2 |

## If / Else

| Code | Meaning |
|---|---|
| `if (a > b)` | Run if true |
| `else if (a == b)` | Check another condition |
| `else` | Everything else |
| `>` with dates | "after" / later |
| `<` with dates | "before" / earlier |

Tip: read the condition out loud before writing the message.


# 3 Methods Day3

| Topic | Meaning | Example |
|---|---|---|
| Method | Reusable block of code with a name | `decimal CalculateLateFee(decimal total, int days)` |
| Return type | What the method gives back | `int`, `string`, `decimal` |
| `void` | Returns nothing | `void PrintLine(string text)` |
| Parameters | Inputs, each with a type | `(DateOnly today, DateOnly dueDate)` |
| `return` | Sends the result back and exits | `return today.DayNumber - dueDate.DayNumber;` |
| `=>` | One-line method | `int Add(int a, int b) => a + b;` |
| Naming | Methods use PascalCase | `GetStatus`, `CalculateLateFee` |
| Calling | Pass values in the same order | `GetDaysLate(today, dueDate)` |

### Rules
- A parameter that's passed in but not used does nothing. Use it or remove it.
- Calculation methods **return** values, and the main code **prints** them.
- Use `Math.Abs` only for display, never for calculation.
- If every branch returns the same thing, remove the `if`.
- **CS0161** "not all code paths return a value": end with a final `return` with no `if`.
- `"text"` is plain text, `$"text {code}"` runs the code.
- `'A'` = char, `"A"` = string. Dates are passed as `new DateOnly(2026, 12, 5)`.
- Ternary `? :` for 2 choices, `if / else if` for 3 or more.
- A ternary inside `$"{ }"` needs brackets: `{(a ? b : c)}`.

## Properties (get / set)

| Syntax | Meaning | Example use |
|---|---|---|
| `{ get; set; }` | Read + write anywhere | Phone |
| `{ get; private set; }` | Write only inside the class | IsPaid (via MarkAsPaid) |
| `{ get; init; }` | Write only when creating | Id, Flat |
| `{ get; }` | Write only in constructor | CreatedAt |
| `=> expression` | Calculated, no storage | `TotalDue => Rent + Maintenance` |
| `required` | Must be set when creating | Name |
| Full property + `_field` | Custom logic / validation | Rent cannot be negative |
| `value` | The value being assigned in `set` | `_rent = value;` |

- Field = plain variable (keep private). Property = controlled access (make public).
- Property → no `()`, Method → `()`: `t.TotalDue` vs `t.GetLateFee(today)`.

## List

**Definition:** A collection that stores many items of the same type, in order, and grows/shrinks automatically. (Like a JS array, but type-safe.)

| Code | Meaning | Example |
|---|---|---|
| `List<T>` | List that holds type T | `List<Tenant>`, `List<string>` |
| `new List<T>()` | Create empty list | `List<Tenant> tenants = new List<Tenant>();` |
| `.Add(x)` | Add item at end | `tenants.Add(t);` |
| `[i]` | Get item by position (starts at 0) | `tenants[0].Name` |
| `.Count` | Number of items | `tenants.Count` |
| `.Remove(x)` | Remove an item | `tenants.Remove(t);` |
| `.RemoveAt(i)` | Remove by position | `tenants.RemoveAt(0);` |
| `.Contains(x)` | Is it in the list? | `flats.Contains("A-224")` |
| `foreach` | Go through every item | `foreach (Tenant t in tenants)` |

**Steps:** Create → Add → Loop
**Use when:** you have many of the same thing (tenants, payments, flats)