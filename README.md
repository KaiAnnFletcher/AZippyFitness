# AZippyFitness

AZippyFitness is an ASP.NET Core MVC web application (targeting .NET 6) for managing fitness center operations, including members, personal trainers, fitness classes, class sessions, and class enrollees.

## Features

- **Member Management** — Track member details, membership types, membership statuses, and locations.
- **Personal Trainers** — Manage trainer profiles and assignments.
- **Fitness Classes** — Create, edit, and browse available fitness classes.
- **Class Sessions** — Schedule sessions for fitness classes.
- **Class Enrollees** — Manage member enrollment in class sessions.

## Tech Stack

- [.NET 6](https://dotnet.microsoft.com/download/dotnet/6.0)
- ASP.NET Core MVC
- Entity Framework Core 6 (SQL Server provider)
- Razor Views (`.cshtml`)
- Bootstrap (via `wwwroot/lib`)

## Project Structure

AZippyFitness/
??? Controllers/        # MVC controllers (FitnessClass, PersonalTrainer, ClassSession, ClassEnrollee, etc.)
??? Models/              # EF Core entities and MemberDbContext
??? Views/               # Razor views organized by controller
??? wwwroot/             # Static assets (CSS, JS, images, client-side libraries)
??? Program.cs           # Application startup and service configuration
??? appsettings.json     # Configuration, including the DBConnect connection string

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- SQL Server (LocalDB, Express, or full instance)
- Visual Studio 2022 (recommended) or another compatible IDE

## Getting Started

1. **Clone the repository**

   git clone https://github.com/KaiAnnFletcher/AZippyFitness.git

2. **Configure the database connection**

Update the `DBConnect` connection string in `appsettings.json` to point to your SQL Server instance.

3. **Apply migrations**

From the `AZippyFitness` project directory, run:

   dotnet ef database update

4. **Run the application**

   dotnet run

Or press `F5` in Visual Studio to build and launch the app.

5. **Browse the app**

Navigate to the URL shown in the console output (e.g., `https://localhost:xxxx`).

## Database

The application uses `MemberDbContext` (Entity Framework Core) with the following entity sets:

- `FitnessClasses`
- `PersonalTrainers`
- `ClassSessions`
- `ClassEnrollees`
- `Members`
- `MembershipTypes`
- `MembershipStatuses`
- `MemberLocations`

Seed data for sample members and locations is configured in `OnModelCreating`.

## License

This project does not currently specify a license. Contact the repository owner for usage permissions.