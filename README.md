# OpsDesk

OpsDesk is an IT help desk and ticket management system.
Employees create tickets, technicians work on them, and admins manage the system.

This is a learning project. It is still in progress, and I add new features step by step.

## Tech Stack

- ASP.NET Core MVC (.NET 9)
- Entity Framework Core
- SQL Server (LocalDB for development)
- ASP.NET Core Identity
- xUnit

## Features

Done:

- Registration and login with ASP.NET Core Identity
- Three roles: Employee, Technician, Admin
- Admin account is created at startup (the password is read from user secrets)
- Category management for admins (create, rename, activate and deactivate)
- Ticket status rules (Open, In Progress, Pending, Resolved, Closed) written as a state machine
- Unit tests for the status rules
- SLA deadlines by priority (Critical 4h, High 8h, Medium 24h, Low 72h)

## Roadmap

- [ ] Ticket pages (create, list, details)
- [ ] Ticket history log
- [ ] Comments on tickets
- [ ] Resource-based authorization (ownership checks)
- [ ] Concurrency handling
- [ ] REST API with Swagger
- [ ] SignalR for live updates
- [ ] Background service for SLA checks
- [ ] Docker support

## Getting Started

1. Clone the repository:
   ```
   git clone https://github.com/<your-username>/OpsDesk.git
   cd OpsDesk/OpsDesk
   ```
2. Set the admin account with user secrets:
   ```
   dotnet user-secrets set "SeedAdmin:Email" "admin@opsdesk.local"
   dotnet user-secrets set "SeedAdmin:Password" "<choose-a-strong-password>"
   ```
3. Apply the database migrations:
   ```
   dotnet ef database update
   ```
4. Run the project:
   ```
   dotnet run
   ```
5. Log in with the admin email and password from step 2.

## Run the Tests

```
dotnet test
```
