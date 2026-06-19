# CharleysNails

A modern nail salon booking platform built with ASP.NET Core MVC, Entity Framework Core, SQL Server, and ASP.NET Identity.

The application demonstrates layered architecture, authentication, appointment scheduling, service management, and responsive UI design.
---

## Features

- Customer appointment booking
- Salon service catalog with pricing and images
- ASP.NET Identity authentication and authorization
- Role-based admin functionality
- Responsive Bootstrap UI
- SQL Server database integration
- Entity Framework Core data access
- Layered architecture with separation of concerns
- Unit and integration test projects
- Email messaging service integration
- Appointment availability calculations and scheduling logic

---

## Tech Stack

### Backend
- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- SQL Server Express
- ASP.NET Identity

### Frontend
- Razor Views
- Bootstrap
- JavaScript
- HTML5 / CSS3

### Architecture & Tooling
- Repository Pattern
- Service Layer Architecture
- AutoMapper / Mapping Layer
- xUnit Testing
- Git & GitHub
- StyleCop Analyzers

---

## Solution Structure

```text
Data/
    CharleysNails.Data

Services/
    CharleysNails.Services
    CharleysNails.Services.Data
    CharleysNails.Services.Mapping
    CharleysNails.Services.Messaging

Web/
    CharleysNails.Web
    CharleysNails.Web.Infrastructure
    CharleysNails.Web.ViewModels

Tests/
    CharleysNails.Services.Data.Tests
    CharleysNails.Services.Messaging.Tests
    CharleysNails.Web.Tests
```

---

## Architecture Overview

The application follows a layered architecture designed to separate responsibilities between:

- Data access
- Business logic
- Mapping
- Messaging services
- Presentation/UI

This structure improves:
- maintainability
- testability
- scalability
- separation of concerns

---

## Database

The application uses SQL Server with Entity Framework Core migrations.

Core entities include:
- Users
- Appointments
- Services
- Salon Services
- Blog Posts

---

## Testing

The solution includes:
- Service layer tests
- Messaging service tests
- Web/UI integration tests

Testing stack:
- xUnit
- Selenium
- Moq

---

## Screenshots

_Add screenshots here later._

Recommended screenshots:
- Home page
- Appointment booking flow
- Admin dashboard
- Services page
- Responsive mobile layout

---

## Getting Started

### Prerequisites

- Visual Studio 2026
- .NET 10 SDK
- SQL Server Express

### Run the Application

```bash
git clone <repo-url>
cd CharleysNails
dotnet restore
dotnet build
dotnet run --project Web/CharleysNails.Web
```

---

## License

This project is for educational and portfolio purposes.