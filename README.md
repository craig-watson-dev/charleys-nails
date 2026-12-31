# Charley's Nails

[![Demo: asking the booking assistant for a time, filling in the form, and a holiday greyed out in the calendar](docs/booking-demo.gif)](docs/booking-demo.mp4)

**[Live demo: charleysnails.com](https://charleysnails.com)**

Demo data resets daily, and the first load can take a minute.

[![CI](https://github.com/craig-watson-dev/charleys-nails/actions/workflows/ci.yml/badge.svg)](https://github.com/craig-watson-dev/charleys-nails/actions/workflows/ci.yml)

A booking site for a single nail salon, built with ASP.NET Core MVC on .NET 10, Entity Framework Core, SQL Server and ASP.NET Core Identity.

An AI booking assistant, built on the Claude API (Anthropic), finds open times from plain-English requests.

Customers browse services, pick a free time slot and book. Staff manage appointments, services, the salon profile and the blog. Administrators also manage roles.

## What this demonstrates

**Architecture**
- A layered solution: data (entities, EF Core, repositories), services (business logic, mapping, email) and web (MVC, Razor Pages, view models), each in its own project
- Booking rules kept in the service layer: opening hours, slot availability and status changes are tested without a web host
- Compile-time mapping with Mapperly, soft deletes and audit timestamps applied in the `DbContext`, and a single top-level `Program.cs`

**AI integration**
- Claude Haiku through `Microsoft.Extensions.AI`, with one search-only tool whose strict schema limits the service to an enum of real service names
- Slot buttons are built in C# from the search results, never from the AI's text
- Cost and rate limits: capped message length, output tokens, tool rounds and time, plus limits per visitor and across the site
- Live AI tests call the real API and are kept out of CI

**Security**
- ASP.NET Core Identity with confirmed email, account lockout and role-based areas for staff and administrators
- Anti-forgery validation on every POST, rate limits on the availability, booking and assistant endpoints, and baseline security response headers
- Uploads checked by extension and file signature; deletes are restricted to the uploads folder
- Built-in roles cannot be renamed or deleted, and JavaScript libraries are served from the site; the icon stylesheet comes from a CDN, pinned with an `integrity` hash
- Findings and their fixes are tracked in [`docs/review-2026-12.md`](docs/review-2026-12.md)

**Testing**
- 681 xUnit tests: 265 for the service layer, 20 for the email sender and 396 for the web layer
- 84 of the web tests check the booking page and footer map in a real browser with Playwright
- In-process integration tests run the real request pipeline with `WebApplicationFactory`, covering lockout, rate limits, security headers, error pages and seeding
- GitHub Actions builds every pull request and runs 657 of the tests; the other 24 call the real AI and are run by hand

## Architecture

```mermaid
flowchart TD
    Browser["Browser"] <--> MVC["ASP.NET Core MVC"]
    MVC --> Services["Services layer<br/>booking rules, availability"]
    MVC --> Assistant["Booking assistant"]
    Services --> EF["EF Core"]
    EF --> SQL[("Azure SQL")]
    Assistant <--> Claude["Claude API"]
    Assistant -- "find_open_slots<br/>(its only tool, search-only)" --> Services
```

Claude asks for a search, and the app runs it. The AI never touches the database and can't book.

## Screenshots

| Home | Booking page |
|---|---|
| ![Home page](docs/screenshots/home.webp) | ![Booking page with a service and day chosen, showing the free times](docs/screenshots/booking.webp) |

| Booking assistant | Footer map |
|---|---|
| ![Booking assistant reply with a button for each open time](docs/screenshots/assistant.webp) | ![Map of North Vancouver opened from the footer](docs/screenshots/footer-map.webp) |

| Staff dashboard | Roles |
|---|---|
| ![Staff dashboard with appointment and revenue charts](docs/screenshots/staff-dashboard.webp) | ![Role management page](docs/screenshots/roles.webp) |

## Credits

Started as a fork of [BeautyBooking](https://github.com/marinakolova/BeautyBooking) by Marina Kolova (MIT licence). Since rebuilt as a single-salon app: booking and availability engine, AI booking assistant, staff area, tests and security. The data layer and Identity pages still share code with the original. The original copyright notice is kept in [`LICENSE`](LICENSE).

## Photo credits

- Header and error page photos by Sofia Zhuravetc (spelled Zhuravets on iStock), licensed from Shutterstock (364262915, 370898489), Standard License.
- Footer photo by Sofia Zhuravetc (spelled Zhuravets on iStock), licensed from iStock (689383824), Standard License.

These photos are not covered by this repository's code licence and may not be reused.

## Features

**Customers**
- Browse the service catalogue with prices, durations and images
- Book an appointment from a calendar that only offers free slots
- Optional nail-art add-on, which extends the appointment by 30 minutes
- Booking confirmation email
- View their own appointments and history; rate and review completed appointments

**Staff** (Manager and Administrator roles)
- Dashboard with appointment and revenue charts, and this month's no-shows
- View all appointments and change their status
- Turn services on or off for booking; edit salon contact details
- Show or hide blog posts

**Administrators**
- Add and edit services and blog posts, with image upload
- Edit all salon details
- Create roles and assign them to users; the built-in roles cannot be renamed or deleted

**Booking rules**
- Opening hours: Monday to Friday 10 am to 7 pm, Saturday 10 am to 6 pm, closed Sunday (Pacific time); set once in `AppointmentSettings`, which the footer also reads
- Closed on BC statutory holidays, on the day itself only; `BcHolidays` works out the dates for any year
- Slots start every 30 minutes, with a 10-minute buffer before and after each appointment
- Declined and cancelled appointments free their slot; they can only be confirmed again while it is still free
- Confirmed appointments become completed once they have ended
- Staff can mark a confirmed appointment as a no-show from its start time on, even after it has ended; a no-show cannot be reviewed
- The price is stored on the appointment at booking time

**Accounts and security**
- Email confirmation required to sign in
- Account lockout after five failed sign-ins
- Optional two-factor authentication with an authenticator app (QR code setup) and recovery codes
- Anti-forgery validation on every POST
- Uploaded images are checked by extension and file signature

## AI booking assistant

A panel on the Services page finds open times from plain-English requests, such as "gel nails Saturday afternoon". It can't book, change or cancel appointments.

- **How it's built:** `Microsoft.Extensions.AI` with the `Anthropic` package and the `claude-haiku-5-5` model. The AI has one search-only tool, `find_open_slots`. The slot buttons are built in C# from the search results, never from the AI's text.
- **Safety and cost limits:** 300-character messages, 500 output tokens per response, 5 tool rounds and a 20-second timeout. Rate limits allow 5 messages a minute per visitor and 20 across the site. A monthly spend cap is set on the Anthropic account, not in the code.
- **Key setup:** use user-secrets locally (`Anthropic:ApiKey`) and an App Service setting in Azure (`Anthropic__ApiKey`). Never commit a key. Without one, the assistant says it is not available.
- **Tests:** the `LiveAi` tests call the real API, so they are excluded from CI and run by hand. See [Tests](#tests).

## Tech stack

- ASP.NET Core MVC and Razor Pages (.NET 10), C#
- Entity Framework Core 10 with SQL Server
- ASP.NET Core Identity
- Claude API (Anthropic), Microsoft.Extensions.AI
- [Mapperly](https://mapperly.riok.app/) for entity-to-view-model mapping
- [Brevo](https://www.brevo.com) for transactional email
- Bootstrap, JavaScript, flatpickr, Tom Select, Chart.js
- xUnit, Moq and Playwright for tests
- StyleCop analyzers

## Solution structure

```text
Data/
    CharleysNails.Data               Entities, DbContext, migrations, repositories, seeders

Services/
    CharleysNails.Services           Shared utility services
    CharleysNails.Services.Data      Business logic: appointments, availability, services, salon, blog
    CharleysNails.Services.Mapping   Mapperly mappers
    CharleysNails.Services.Messaging Email service and Brevo sender

Web/
    CharleysNails.Web                MVC app: controllers, views, Staff and Administration areas, Identity pages
    CharleysNails.Web.ViewModels     View models and input models

Tests/
    CharleysNails.Services.Data.Tests
    CharleysNails.Services.Messaging.Tests
    CharleysNails.Web.Tests
```

Core entities: `ApplicationUser`, `ApplicationRole`, `Appointment`, `AppointmentStatus`, `AppointmentRating`, `Service`, `Salon`, `BlogPost`.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (the version is pinned in `global.json`)
- SQL Server Express, reachable as `.\SQLEXPRESS`
- The EF Core command-line tool: `dotnet tool install --global dotnet-ef`

### Set up and run

```bash
git clone https://github.com/craig-watson-dev/charleys-nails.git
cd charleys-nails

# 1. Choose a password for the seeded demo accounts.
#    It must meet the password policy: 8+ characters with upper case, lower case, a digit and a symbol.
dotnet user-secrets set "SeedAccounts:Password" "<your-password>" --project Web/CharleysNails.Web

# 2. Create the database.
dotnet ef database update --project Data/CharleysNails.Data --startup-project Web/CharleysNails.Web

# 3. Trust the local HTTPS certificate (once per machine).
dotnet dev-certs https --trust

# 4. Run.
dotnet run --project Web/CharleysNails.Web
```

Then open <https://localhost:5001>.

Notes:

- The connection string is in `Web/CharleysNails.Web/appsettings.json` and `Data/CharleysNails.Data/appsettings.json`. Change both if your SQL Server instance is not `.\SQLEXPRESS`.
- Step 1 is required. In Development the app seeds demo accounts on startup and stops with an error if `SeedAccounts:Password` is missing.
- The seeded demo accounts are fictitious and all use the password from step 1: `admin@example.com` (Administrator), `manager@example.com` (Manager) and five customers such as `casey.customer@example.com`.
- In Development the sign-in page shows a panel that fills in the seeded accounts. Demo accounts, appointments, ratings and blog posts are seeded only in Development and demo mode; roles, appointment statuses, services and the salon are seeded in every environment.
- Email is optional locally. Without a `Brevo:ApiKey` the app starts with email disabled and prints a warning. See [`EMAIL_SETUP.md`](EMAIL_SETUP.md) to enable it.
- The booking assistant is optional. Without an `Anthropic:ApiKey` it answers that it is not available. To enable it: `dotnet user-secrets set "Anthropic:ApiKey" "<your-key>" --project Web/CharleysNails.Web`.

## Before deploying

- Set `AllowedHosts` in `Web/CharleysNails.Web/appsettings.json` (or an environment-specific file) to the site's real host name. It is `*` today, which accepts any host name.
- Set `Brevo:ApiKey` through the host's secret store. The app refuses to start in Production without it, unless demo mode is on (below).
- The seeded-accounts quick-login panel on the login page only renders in Development and demo mode. Do not run a public site in the Development environment.

## Deploy the demo to Azure

Demo mode runs the app as a public demo with fictitious data. It is meant for Azure App Service (Linux, Free F1) with Azure SQL. The app runs in the Production environment with these app settings (Configuration → Application settings). None of the values belong in the repository.

| App setting | Value |
|-------------|-------|
| `DemoMode` | `true` |
| `ConnectionStrings__DefaultConnection` | The Azure SQL connection string. The database must be empty, and used only for the demo. |
| `SeedAccounts__Password` | Password for the public demo accounts. It is shown on the login page. |
| `SeedAccounts__AdminPassword` | Your own password for `admin@example.com`. It must differ from the one above. If it is missing, nobody can sign in to that account. |
| `AllowedHosts` | The site's host name, for example `<app-name>.azurewebsites.net` |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true`, so the app sees the visitor's real address and HTTPS behind Azure's proxy |

The app refuses to start if a required setting is missing or still has the local default from `appsettings.json`.

Publish with `dotnet publish Web/CharleysNails.Web -c Release` from a clean checkout. Publishing from a working folder also copies any images you uploaded locally.

Images are served as smaller WebP copies, stored next to each original. Uploads get theirs when they are saved. After adding or changing an image that comes with the site, run `dotnet run tools/resize-images.cs` and commit the copies.

The startup command must be `bash /home/site/wwwroot/start.sh`; the pipeline sets it. A deploy overwrites the site's files while the old version is still running, which used to make every page fail for about 30 seconds. `start.sh` runs the app from its own copy of the code, so the old version keeps working until Azure replaces it. To go back to Azure's default, clear the startup command (Configuration → General settings) and remove `startUpCommand` from `azure-pipelines.yml`.

With demo mode on:

- **Paused database:** the free Azure SQL tier pauses when idle and takes about a minute to resume. Meanwhile visitors see a "waking up" page that reloads every 10 seconds until the page they asked for is ready. Submitted forms wait instead, so nothing typed is lost.
- **Health check:** `/healthz` returns 200 whenever the app is running, without using the database. The free plan stops the app after about 20 idle minutes, and starting it again can take long enough for browsers to time out. An uptime monitor that requests `/healthz` every 10 minutes prevents that, while the database can still pause.
- **Database:** migrations are applied at startup. If the last reset was over 24 hours ago, **all data is wiped** and reseeded. This happens at startup, or when the first visitor arrives after the 24 hours are up; visitors see the "waking up" page while it runs. The app refuses to use a database that already has users and was not created by demo mode.
- **Accounts:** the login page offers a Demo Admin, a Manager and five customers. They can open every page their role allows, but cannot change roles, edit the salon details, remove services or posts, upload images, or change how they sign in. Your own `admin@example.com` account is not shown and not restricted. Both passwords return to the app settings at each start.
- **Registration** is off, so the demo does not collect personal details.
- **Email** is never sent, even with a Brevo key. Messages go to a public outbox page linked from the banner, with account links removed.

## Tests

```bash
dotnet test
```

The suite covers the service layer, the email sender and the web layer (controller tests and in-process integration tests). Tests run against the EF Core in-memory provider, so they need no database.

The booking calendar is also tested in a real browser, which needs Google Chrome. GitHub Actions runs these tests on every pull request. The Azure deploy pipeline skips them and the `LiveAi` tests below, and so can you:

```bash
dotnet test --filter "Category!=Browser&Category!=LiveAi"
```

The `LiveAi` tests send 24 messages to the real Anthropic API, which costs a little. They are skipped without an `Anthropic:ApiKey` in user-secrets, and never run in CI. To run only these, or everything else:

```bash
dotnet test --filter "Category=LiveAi"
dotnet test --filter "Category!=LiveAi"
```

## Documentation

- [`docs/application-design.md`](docs/application-design.md): application design
- [`docs/style-guide.md`](docs/style-guide.md): button styles and which class to use
- [`docs/schema-decisions.md`](docs/schema-decisions.md): database schema decisions
- [`docs/review-2026-12.md`](docs/review-2026-12.md): December 2026 code review and open findings
- [`docs/security-audit-todo.md`](docs/security-audit-todo.md): earlier security audit and its status
- [`EMAIL_SETUP.md`](EMAIL_SETUP.md): email configuration

## Licence

MIT. See [`LICENSE`](LICENSE). The licence and its copyright notice come from the original BeautyBooking project by Marina Kolova and are retained as the licence requires.
