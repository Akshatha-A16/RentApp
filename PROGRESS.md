# RentApp – Learning Progress

> Rule: a concept is ✅ only after it is **used in the app**, not just read.
> Mark: `[ ]` not started · `[~]` learning · `[x]` used in app

**Started:** ____________ **Backend locked:** .NET (C#) – no switching until V1 is live.

---

## Phase 1 – C# Basics (console app: `RentApp.Console`)
| # | Concept | Used in app for | Status | Date |
|---|---|---|---|---|
| 1 | Project setup, `dotnet new/run`, Program.cs | First run | [ ] | |
| 2 | Variables & types (`string`, `int`, `decimal`, `bool`) | Tenant name, rent amount | [ ] | |
| 3 | `DateTime` / `DateOnly` | Rent due date | [ ] | |
| 4 | `if / else`, `switch` | Is rent late? | [ ] | |
| 5 | Methods (functions) | `CalculateLateFee()` | [ ] | |
| 6 | Classes & objects | `Tenant`, `Property` | [ ] | |
| 7 | Properties, constructors | `new Tenant(name, phone)` | [ ] | |
| 8 | Enums | `PaymentStatus { Pending, Paid, Overdue }` | [ ] | |
| 9 | `List<T>`, `Dictionary<K,V>` | List of tenants | [ ] | |
| 10 | Loops (`foreach`, `for`) | Print all tenants | [ ] | |
| 11 | LINQ (`Where`, `Select`, `Sum`, `OrderBy`) | Overdue tenants, total collected | [ ] | |
| 12 | Null handling (`?`, `??`, nullable types) | Optional email | [ ] | |
| 13 | Exceptions (`try/catch`, custom exceptions) | Invalid rent amount | [ ] | |
| 14 | Interfaces | `ITenantRepository` | [ ] | |
| 15 | Inheritance & abstract classes | `BaseEntity` (Id, CreatedAt) | [ ] | |
| 16 | `async / await`, `Task` | Save/load tenants | [ ] | |
| 17 | Reading/writing JSON files | Store tenants in a file | [ ] | |
| 18 | 🏁 **Mini project:** console rent tracker | Add tenant, mark paid, list overdue | [ ] | |

## Phase 2 – ASP.NET Core Web API (`RentApp.Api`)
| # | Concept | Used in app for | Status | Date |
|---|---|---|---|---|
| 19 | Web API project structure, `Program.cs` | Create API | [ ] | |
| 20 | Controllers & routing | `GET /api/tenants` | [ ] | |
| 21 | HTTP verbs & status codes | Create/update/delete tenant | [ ] | |
| 22 | DTOs & model validation | `CreateTenantRequest` | [ ] | |
| 23 | Dependency Injection | `ITenantService` | [ ] | |
| 24 | Configuration (`appsettings.json`) | Connection string | [ ] | |
| 25 | Logging | Log payments | [ ] | |
| 26 | Swagger / OpenAPI | Test API in browser | [ ] | |
| 27 | Middleware & global error handling | Clean error responses | [ ] | |

## Phase 3 – Database (EF Core + PostgreSQL)
| # | Concept | Used in app for | Status | Date |
|---|---|---|---|---|
| 28 | EF Core `DbContext`, entities | Tenants table | [ ] | |
| 29 | Migrations | Create/update DB | [ ] | |
| 30 | Relationships (1-many, many-many) | Property → Units → Leases | [ ] | |
| 31 | Querying with LINQ + EF | Overdue rent report | [ ] | |
| 32 | Pagination, filtering, indexes | Fast list for 5,000 tenants | [ ] | |
| 33 | Multi-tenancy (`OrganizationId` filter) | Each owner sees only own data | [ ] | |

## Phase 4 – Auth & Roles
| # | Concept | Used in app for | Status | Date |
|---|---|---|---|---|
| 34 | ASP.NET Core Identity | Users | [ ] | |
| 35 | JWT authentication | Login API | [ ] | |
| 36 | Role/policy authorization | Owner / Manager / Tenant | [ ] | |
| 37 | OTP login (mobile) | Tenant login | [ ] | |

## Phase 5 – Frontend & Features
| # | Concept | Used in app for | Status | Date |
|---|---|---|---|---|
| 38 | CORS + React calling API | Tenant list in React | [ ] | |
| 39 | Hangfire background jobs | Monthly rent generation | [ ] | |
| 40 | File upload (agreements, ID proof) | Documents | [ ] | |
| 41 | PDF generation | Rent receipt | [ ] | |
| 42 | Payment gateway (Razorpay UPI) | Online rent | [ ] | |
| 43 | WhatsApp/SMS reminders | Due reminders | [ ] | |
| 44 | Unit testing (xUnit) | Test late-fee logic | [ ] | |

## Phase 6 – Release
| # | Concept | Used in app for | Status | Date |
|---|---|---|---|---|
| 45 | Docker basics | Package app | [ ] | |
| 46 | Deploy to server + HTTPS | Go live | [ ] | |
| 47 | Backups & monitoring | Safety | [ ] | |

---

## Session Log
| Session | Date | Concept(s) | What I built | Time |
|---|---|---|---|---|
| 1 | | | | |

## Quiz Scores (every 10 sessions)
| After session | Score | Weak topics to revise |
|---|---|---|
| | | |
