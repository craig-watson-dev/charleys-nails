# Charley's Nails Application Design

This document illustrates the application design above the database layer. It is intended as a resume-friendly architecture view: what the application does, how responsibilities are separated, and where the most important business rules live.

## Best Diagram Strategy

For this application, the clearest portfolio presentation is a small set of C4-style diagrams:

1. **System context**: who uses the app and which external systems it talks to.
2. **Container/component view**: how the ASP.NET Core MVC app is divided into web, services, data, mapping, messaging, and tests.
3. **Key workflow view**: how appointment browsing, staff moderation, booking availability, and email flow through the design.
4. **Portfolio readiness notes**: what is already strong, and what should be tightened before presenting the project professionally.

The database ERD should stay separate. The application diagram should emphasize roles, boundaries, dependency direction, and business rules.

## System Context

```mermaid
flowchart LR
    customer["Customer<br/>Books and reviews appointments"]
    staff["Staff / Salon Manager<br/>Reviews appointments and salon operations"]
    admin["Administrator<br/>Manages roles, services, blog content, and staff access"]

    app["Charley's Nails<br/>ASP.NET Core MVC application"]
    sql["SQL Server<br/>Application and Identity data"]
    brevo["Brevo SMTP API<br/>Transactional email"]
    browser["Browser<br/>Razor views, partials, CSS, JavaScript"]

    customer --> browser
    staff --> browser
    admin --> browser
    browser --> app

    app --> sql
    app --> brevo
```

## Application Architecture

```mermaid
flowchart TB
    subgraph Client["Client Experience"]
        browser["Browser"]
        razor["Razor views<br/>layouts, partials, editor templates"]
        assets["Static assets<br/>CSS, JavaScript, images, Bootstrap"]
        browser --> razor
        browser --> assets
    end

    subgraph Web["CharleysNails.Web"]
        startup["Program.cs / middleware<br/>routing, Identity, antiforgery, DI, seeding"]
        publicControllers["Public MVC controllers<br/>Home, BlogPosts, Appointments, Salons"]
        staffArea["Staff area controllers<br/>Dashboard, Appointments, Salons, SalonServices"]
        adminArea["Administration area<br/>role management, blog administration"]
        identityPages["ASP.NET Core Identity Razor Pages<br/>login, registration, account management"]
        viewComponents["View components<br/>latest blog posts, salons list, appointment widgets"]
        validators["Helpers and validation<br/>image validation, input model attributes"]
    end

    subgraph ViewModels["CharleysNails.Web.ViewModels"]
        inputModels["Input models<br/>forms and validation"]
        displayModels["Display view models<br/>page and partial projections"]
        pagination["Pagination helpers"]
    end

    subgraph Services["Application Services"]
        dataServices["CharleysNails.Services.Data<br/>appointments, availability, salons, services, blog posts"]
        rules["Pure business rules<br/>appointment status transitions"]
        clock["Clock abstraction<br/>PacificClock / test fakes"]
        mapping["CharleysNails.Services.Mapping<br/>Mapperly projection helpers"]
        messaging["CharleysNails.Services.Messaging<br/>IEmailService, BrevoEmailSender, NullEmailService"]
    end

    subgraph Data["CharleysNails.Data"]
        repositories["Repository abstractions<br/>IRepository, IDeletableEntityRepository"]
        efRepos["EF repositories<br/>EfRepository, EfDeletableEntityRepository"]
        dbContext["ApplicationDbContext<br/>Identity + domain DbSets"]
        entities["Domain entities<br/>Appointment, Service, Salon, BlogPost, Rating"]
        configs["EF configurations<br/>relations, indexes, Identity options"]
        seeding["Startup seeders<br/>roles, accounts, statuses, services, salons, posts"]
    end

    subgraph External["External / Runtime Dependencies"]
        sql["SQL Server"]
        brevo["Brevo REST API"]
        identity["ASP.NET Core Identity"]
    end

    subgraph Tests["Test Projects"]
        serviceTests["Services.Data.Tests<br/>business rules and service behavior"]
        messagingTests["Services.Messaging.Tests<br/>email sender and null sender"]
        webTests["Web.Tests<br/>web-level tests"]
    end

    browser --> publicControllers
    browser --> staffArea
    browser --> adminArea
    browser --> identityPages

    startup --> publicControllers
    startup --> staffArea
    startup --> adminArea
    startup --> identityPages
    startup --> seeding

    publicControllers --> inputModels
    publicControllers --> displayModels
    staffArea --> inputModels
    staffArea --> displayModels
    adminArea --> inputModels
    adminArea --> displayModels
    viewComponents --> displayModels

    publicControllers --> dataServices
    staffArea --> dataServices
    adminArea --> dataServices
    identityPages --> messaging

    dataServices --> repositories
    dataServices --> rules
    dataServices --> clock
    dataServices --> mapping
    dataServices --> displayModels
    messaging --> brevo

    repositories --> efRepos
    efRepos --> dbContext
    dbContext --> entities
    dbContext --> configs
    dbContext --> identity
    dbContext --> sql
    seeding --> dbContext

    serviceTests --> dataServices
    serviceTests --> clock
    messagingTests --> messaging
    webTests --> publicControllers
    webTests --> staffArea
```

## Current Appointment Flows

The current active controllers support:

- Customer appointment list: signed-in customers can view their own appointments.
- Staff appointment moderation: staff and salon managers can view all appointments, inspect details, load customer history, and update statuses through service-enforced rules.
- Administration: administrators can manage roles and administrative content.
- Identity: ASP.NET Core Identity handles authentication, account management, roles, email confirmation, password reset, and 2FA pages.

The availability engine and booking email service are implemented in the service layer, but the public booking actions in `AppointmentsController` are currently commented out. The views and JavaScript still reference `MakeAnAppointment`, `AvailableSlots`, `BookingConfirmed`, and rating actions, so restoring that controller flow should be treated as a portfolio-readiness item.

## Target Booking Flow

```mermaid
sequenceDiagram
    autonumber
    actor Customer
    participant Browser
    participant AppointmentsController as Customer AppointmentsController
    participant AvailabilityService
    participant AppointmentsService
    participant Repositories
    participant DbContext as ApplicationDbContext
    participant EmailService as IEmailService
    participant Brevo as Brevo API

    Customer->>Browser: Choose service, date, and optional nail art
    Browser->>AppointmentsController: Request available slots
    AppointmentsController->>AvailabilityService: GetAvailableSlotsAsync(date, serviceId, hasNailArt)
    AvailabilityService->>Repositories: Load service duration and existing appointments
    Repositories->>DbContext: EF Core query
    DbContext-->>Repositories: Service and blocked appointment windows
    AvailabilityService-->>AppointmentsController: Valid start times
    AppointmentsController-->>Browser: JSON slot list

    Customer->>Browser: Submit booking
    Browser->>AppointmentsController: POST appointment form
    AppointmentsController->>AvailabilityService: Re-check slot availability
    AvailabilityService-->>AppointmentsController: Slot still available
    AppointmentsController->>AppointmentsService: AddAsync(userId, serviceId, scheduledFor, hasNailArt)
    AppointmentsService->>Repositories: Create confirmed appointment (auto-confirm, price captured)
    Repositories->>DbContext: SaveChangesAsync
    DbContext-->>Repositories: Audit fields and soft-delete filters applied
    AppointmentsController->>EmailService: Send booking confirmation
    EmailService->>Brevo: Send transactional email
    AppointmentsController-->>Browser: Booking confirmation page
```

This flow matches the implemented service responsibilities: `AvailabilityService` calculates valid slots, `AppointmentsService` creates appointments already in the Confirmed status (the Phase 1 auto-confirm decision in `PHASE1_PLAN.md`), and `IEmailService` provides the transactional email boundary. In the current code the booking actions live on the public `ServicesController`, which sends the confirmation email after the appointment is saved; an email failure is logged and does not undo the booking. Staff can still decline or cancel an appointment afterwards from the staff appointment details page.

## Staff Appointment Moderation Flow

```mermaid
sequenceDiagram
    autonumber
    actor Staff
    participant Browser
    participant StaffController as Staff AppointmentsController
    participant AppointmentsService
    participant Rules as AppointmentStatusRules
    participant Repositories
    participant DbContext as ApplicationDbContext

    Staff->>Browser: Open Staff / Appointments
    Browser->>StaffController: GET Index
    StaffController->>AppointmentsService: GetAllAsync + GetAllStatusesAsync
    AppointmentsService->>Repositories: Query appointments and statuses
    Repositories->>DbContext: EF Core projection query
    DbContext-->>Repositories: Appointment data
    StaffController-->>Browser: Appointments table with status controls

    Staff->>Browser: Change appointment status
    Browser->>StaffController: POST SetStatus(id, statusName)
    StaffController->>AppointmentsService: SetStatusAsync(id, statusName)
    AppointmentsService->>Rules: Resolve time state and validate transition
    Rules-->>AppointmentsService: Allowed or rejected
    AppointmentsService->>Repositories: Save status change
    Repositories->>DbContext: SaveChangesAsync
    StaffController-->>Browser: JSON success/failure
```

## Responsibilities By Layer

| Layer | Responsibility | Examples in this app |
| --- | --- | --- |
| Web | HTTP endpoints, role-gated areas, Razor rendering, partial updates, form validation entry points | Public MVC controllers, Staff area, Administration area, Identity Razor Pages |
| ViewModels | Stable contracts between controllers/services and Razor views | appointment lists/details, salon edit models, service input models, paginated blog lists |
| Services.Data | Business use cases and read/write orchestration | appointment creation, dashboard metrics, availability calculation, salon/service management |
| Services.Mapping | Query projection from entities to view models | appointment, blog post, salon, service mappers |
| Services.Messaging | Email boundary and production/fallback implementations | BrevoEmailSender, NullEmailService, Identity email sender integration |
| Data | EF Core persistence, Identity data model, repository implementation, audit/soft-delete behavior | ApplicationDbContext, repositories, entity configurations, seeders |
| Tests | Confidence around core behavior and integration seams | service tests, messaging tests, web tests |

## Design Strengths To Highlight On A Resume

- **Layered ASP.NET Core MVC architecture** with separate Web, ViewModels, Services, Data, Mapping, Messaging, and Tests projects.
- **Role-aware application surfaces** for customers, staff/salon managers, and administrators.
- **Repository abstraction over EF Core**, including a deletable-entity repository for soft-delete behavior.
- **Centralized audit and soft-delete infrastructure** in `ApplicationDbContext`.
- **Business rules isolated from controllers**, especially appointment time-state transitions.
- **Availability engine** that accounts for service duration, optional nail-art time, buffer time, business hours, existing appointments, and past slots.
- **Transactional email abstraction** with a production Brevo implementation and a safe null sender for local development.
- **ASP.NET Core Identity integration** for authentication, authorization, roles, and account management.
- **Testable time dependency** through `ISystemClock` and fake clock tests.
- **Reusable UI composition** through Razor partials, editor templates, shared components, and view components.

## Portfolio Readiness Findings

- **Restore the public booking controller flow.** `AvailabilityService`, booking views, and date-picker JavaScript exist, but the active public `AppointmentsController` currently only serves the appointment list.
- **Keep the Staff area as a centerpiece.** The staff appointment moderation flow is clean: controller actions stay thin, status rules live in the service layer, and partial/JSON endpoints support a smoother UI.
- **Turn the architecture diagram into README material.** The architecture and resume caption above are good candidates for the repository README once the booking flow is active.
- **Consider adding a short "architecture decisions" section.** Employers will notice concise explanations for soft deletes, audit fields, service-layer rules, email abstraction, and testable time.

## Suggested Resume Caption

Charley's Nails is a layered ASP.NET Core MVC booking and salon-management application. It separates presentation, business services, mapping, persistence, and messaging into dedicated projects; uses ASP.NET Core Identity for role-based access; implements appointment availability and status-transition rules in testable services; and persists data through EF Core repositories with soft-delete and audit behavior.
