# Phase 1 Audit — BeautyBooking Codebase

**Branch:** `docs/phase1-audit`
**Scope:** Read-only investigation. No source files were modified.

---

## Solution structure

```
BeautyBooking.sln
├── BeautyBooking.Common/                   — GlobalConstants, shared across all layers
├── Data/
│   ├── BeautyBooking.Data.Models/          — Domain entities
│   ├── BeautyBooking.Data.Common/          — Base model interfaces/classes, repository interfaces
│   └── BeautyBooking.Data/                 — EF Core DbContext, migrations, seeding, repositories
├── Services/
│   ├── BeautyBooking.Services.Data/        — Data-access services (appointments, salons, etc.)
│   ├── BeautyBooking.Services.Mapping/     — Mapperly mappers (entity → view model projections)
│   ├── BeautyBooking.Services.Messaging/   — IEmailService, BrevoEmailSender, NullEmailService
│   └── BeautyBooking.Services/             — Utility services (DateTimeParser, Cloudinary)
├── Web/
│   ├── BeautyBooking.Web/                  — MVC app: controllers, Razor views, Areas, Startup
│   ├── BeautyBooking.Web.ViewModels/       — View models and input models
│   └── BeautyBooking.Web.Infrastructure/  — ViewComponents (the code-behind lives here)
└── Tests/
    ├── BeautyBooking.Services.Data.Tests/
    ├── BeautyBooking.Services.Messaging.Tests/
    ├── BeautyBooking.Web.Tests/
    └── Sandbox/
```

---

## 1. Entities and relationships

### Entity inventory

**`Appointment`** — `Data/BeautyBooking.Data.Models/Appointment.cs`
- `Id` (string, GUID-generated)
- `DateTime` (DateTime — **not** DateTimeOffset; no time-zone info)
- `UserId` (string, FK → ApplicationUser) [Required]
- `SalonId` (string, FK → Salon) [Required]
- `ServiceId` (int, FK → Service)
- `Confirmed` (bool? — null = pending, true = confirmed, false = declined)
- `IsSalonRatedByTheUser` (bool?)
- Inherits `BaseDeletableModel<string>` (soft-delete: `IsDeleted`, `DeletedOn`, `CreatedOn`, `ModifiedOn`)
- **No `Duration` field.** Service duration is not stored anywhere in the current schema.

**`Service`** — `Data/BeautyBooking.Data.Models/Service.cs`
- `Id` (int, auto-increment)
- `Name` (string, max 40)
- `CategoryId` (int, FK → Category)
- `Description` (string, max 700)
- `ImageUrl` (string)
- `Salons` (ICollection\<SalonService\>)
- `Appointments` (ICollection\<Appointment\>)
- Inherits `BaseDeletableModel<int>`
- **No `DurationMinutes` or equivalent field.**

**`Salon`** — `Data/BeautyBooking.Data.Models/Salon.cs`
- `Id` (string, GUID-generated)
- `Name` (string, max 40)
- `ImageUrl` (string) [Required]
- `OwnerId` (string, FK → ApplicationUser, nullable)
- `CategoryId` (int, FK → Category)
- `CityId` (int, FK → City)
- `Address` (string, max 100) [Required]
- `Rating` (double), `RatersCount` (int)
- `Services` (ICollection\<SalonService\>), `Appointments` (ICollection\<Appointment\>)
- Inherits `BaseDeletableModel<string>`

**`SalonService`** — `Data/BeautyBooking.Data.Models/SalonService.cs` (join entity)
- `Id` (int, auto-increment)
- `SalonId` (string, FK → Salon) [Required]
- `ServiceId` (int, FK → Service)
- `Available` (bool — controls whether the service is bookable at this salon)
- `Price` (decimal)
- `Appointments` (ICollection\<Appointment\>)
- Inherits `BaseDeletableModel<int>`

**`Category`** — `Data/BeautyBooking.Data.Models/Category.cs`
- `Id` (int, auto-increment)
- `Name` (string, max 40), `Description` (string, max 700), `ImageUrl` (string)
- `Services` (ICollection\<Service\>), `Salons` (ICollection\<Salon\>)

**`City`** — `Data/BeautyBooking.Data.Models/City.cs`
- `Id` (int, auto-increment)
- `Name` (string, max 40)
- `Salons` (ICollection\<Salon\>)

**`ApplicationUser`** — `Data/BeautyBooking.Data.Models/ApplicationUser.cs`
- Extends `IdentityUser`
- `FirstName` (string, nullable — added in migration `20260516184309`)
- `CreatedOn`, `ModifiedOn`, `IsDeleted`, `DeletedOn`
- `Appointments` (ICollection\<Appointment\>), `Salons` (ICollection\<Salon\>)

**`ApplicationRole`** — `Data/BeautyBooking.Data.Models/ApplicationRole.cs` (extends IdentityRole; no extra fields)

**`BlogPost`** — `Data/BeautyBooking.Data.Models/BlogPost.cs` (not relevant to booking)

### Relationships diagram

```
City ──────────< Salon >────── Category
                  │
                  │ (SalonService join)
                  ├──────────< SalonService >──── Service ──── Category
                  │                │
                  │                │
                  └──< Appointment >┘
                         │
                    ApplicationUser
```

Key constraints (from `AppointmentConfiguration.cs`):
- `Appointment → SalonService` is configured via composite FK `(SalonId, ServiceId)`, so an
  Appointment is always tied to a specific (Salon, Service) pair — not just a Service alone.

### Seeded state on fresh DB

Pipeline order (`ApplicationDbContextSeeder`): Roles → Accounts → BlogPosts → Categories →
Services → Cities → Salons → SalonServices → Appointments

- **6 Categories** (Classic Manicure, Gel Polish Manicure, Charley's Nail Art, Pedicure, Gel
  Removal Refresh, Nail Extensions) — `CategoriesSeeder`
- **6 Services**, one per category — `ServicesSeeder`
  - Classic Manicure (CategoryId=1), Gel Polish Manicure (CategoryId=2), Charley's Nail Art
    (CategoryId=3), Pedicure (CategoryId=4), Gel Removal & Refresh (CategoryId=5), Nail
    Extensions (CategoryId=6)
- **2 Cities** (not inspected in full, but `GlobalConstants.SeededDataCounts.Cities = 2`)
- **1 Salon** — "Charley's Nails Studio", CityId=1, CategoryId=1, Address="123 Main Street" (later updated to "123 Example Street, V7L 0A1")
- **6 SalonService rows** (all 6 services linked to the 1 salon, all `Available=true`)
- **0 Appointments** seeded

---

## 2. Controllers, Razor pages, and view components

### Web/Controllers

| File | What it does |
|---|---|
| `Controllers/AppointmentsController.cs` | Customer-facing booking: list upcoming, make appointment (GET+POST), cancel, rate past salon. Requires `[Authorize]`. |
| `Controllers/SalonsController.cs` | Browse salons with search/filter/paging; view salon detail page with services list and "book now" links. |
| `Controllers/HomeController.cs` | Home page and error pages. |
| `Controllers/BlogPostsController.cs` | Blog post listing. |
| `Controllers/CategoriesController.cs` | Category listing. |
| `Controllers/BaseController.cs` | Empty base; sets `[Area("")]`. |

### Web/Areas/Administration/Controllers

All inherit `AdministrationController` → requires `[Authorize(Roles = "Administrator")]`.

| File | What it does |
|---|---|
| `Areas/Administration/Controllers/AppointmentsController.cs` | Lists all appointments across all salons (read-only, no confirm/decline). |
| `Areas/Administration/Controllers/SalonsController.cs` | Lists salons; add new salon (with image upload and auto-link of category services); delete salon (seeded ones are protected). |
| `Areas/Administration/Controllers/ServicesController.cs` | Lists services; add new service (auto-links to all salons in category); delete service (seeded ones protected by `SeededDataCounts.Services = 6`). |
| `Areas/Administration/Controllers/CategoriesController.cs` | CRUD for categories. |
| `Areas/Administration/Controllers/CitiesController.cs` | CRUD for cities. |
| `Areas/Administration/Controllers/BlogPostsController.cs` | CRUD for blog posts. |
| `Areas/Administration/Controllers/DashboardController.cs` | Admin dashboard landing. |

### Web/Areas/Manager/Controllers

All inherit `ManagerBaseController` → requires `[Authorize(Roles = "Manager")]`.

| File | What it does |
|---|---|
| `Areas/Manager/Controllers/SalonsController.cs` | Salon manager detail view; toggle service availability (ChangeServiceAvailableStatus); confirm or decline individual appointments. |
| `Areas/Manager/Controllers/DashboardController.cs` | Manager dashboard landing. |

### Views/Appointments

| File | What it does |
|---|---|
| `Views/Appointments/MakeAnAppointment.cshtml` | Date picker + hardcoded 30-min time slot grid (9:00AM–8:30PM); hidden SalonId/ServiceId fields; invokes `SalonServiceDetails` view component. |
| `Views/Appointments/Index.cshtml` | Table of upcoming appointments (date/time, status badge, salon, address, service, cancel link); invokes `PastAppointments` view component below it. |
| `Views/Appointments/CancelAppointment.cshtml` | Confirm-cancel page showing appointment details. |
| `Views/Appointments/RatePastAppointment.cshtml` | 1–5 star rating form for a completed appointment. |
| `Views/Appointments/UnavailableService.cshtml` | Shown when service is not available at the requested salon. |

### Views/Salons

| File | What it does |
|---|---|
| `Views/Salons/Index.cshtml` | Paginated grid of salon cards; invokes `CategoriesSimpleList` view component for filter chips. |
| `Views/Salons/Details.cshtml` | Salon info box + list of available services each with a "book now" link to `Appointments/MakeAnAppointment?salonId=X&serviceId=Y`. |

### Views/Shared/Components (view templates; code-behind in Web.Infrastructure)

| Template file | ViewComponent class | What it does |
|---|---|---|
| `Views/Shared/Components/SalonServiceDetails/Default.cshtml` | `SalonServiceDetailsViewComponent` | Shows Salon, Address, Service on the booking form (fetches `SalonServiceDetailsViewModel` by salonId+serviceId). |
| `Views/Shared/Components/PastAppointments/Default.cshtml` | `PastAppointmentsViewComponent` | Lists the current user's past confirmed appointments with "Rate Salon" and "Book Again" links. |
| `Views/Shared/Components/CategoriesSimpleList/Default.cshtml` | `CategoriesSimpleListViewComponent` | Filter chips on the Salons browse page. |
| `Views/Shared/Components/LatestBlogPosts/Default.cshtml` | `LatestBlogPostsViewComponent` | Home page blog preview. |
| `Areas/Manager/Views/Shared/Components/AllAppointmentsBySalon/Default.cshtml` | `AllAppointmentsBySalonViewComponent` | Manager's per-salon appointment table with Confirm/Decline buttons (scoped to a salonId). |
| `Areas/Manager/Views/Shared/Components/SalonsSimpleList/Default.cshtml` | `SalonsSimpleListViewComponent` | Manager sidebar salon list. |

### Administration views (appointments)

| File | What it does |
|---|---|
| `Areas/Administration/Views/Appointments/Index.cshtml` | Read-only table of all appointments (date, user email, salon, service, status). No confirm/decline — admin can see but not act. |

---

## 3. Current end-to-end booking flow

### Step-by-step

**Step 1 — Browse to a salon.**
Customer navigates `Salons/Index` → sees paginated salon cards → clicks "See Services" → lands on
`Salons/Details/{salonId}`. The view renders all `Available == true` services for that salon.
If the customer is not logged in, the "book now" button shows "Login First" and links to Identity login.

**Step 2 — Initiate booking.**
Customer clicks "book now" → GET `Appointments/MakeAnAppointment?salonId={id}&serviceId={id}`.
`AppointmentsController.MakeAnAppointment` calls `ISalonServicesService.GetByIdAsync(salonId, serviceId)`.
If null or `Available == false`, renders `UnavailableService` view and stops.
Otherwise renders the booking form with an `AppointmentInputModel` pre-populated with SalonId and ServiceId.

**Step 3 — Pick date and time.**
The booking form (`MakeAnAppointment.cshtml`) has two independent parts that do not communicate with the server:
- A client-side Bootstrap date picker (`bootstrap-datepicker.js`).
- A hardcoded static grid of 30-minute slots: 9:00AM, 9:30AM, … 8:30PM (24 slots total). The slots are plain `<div>` elements — clicking one is handled by `date-picker.js` client-side JavaScript which writes the selected time into hidden fields.

Neither the available-hours logic nor existing bookings are consulted. The displayed slots are always the same regardless of day, existing appointments, or Charley's actual working hours.

The `SalonServiceDetails` view component is also invoked inline on the right-hand side to display the salon name, address, and service name.

**Step 4 — Submit.**
POST `Appointments/MakeAnAppointment` with `AppointmentInputModel` (SalonId, ServiceId, Date string, Time string).
- Model state validated against `[ValidateDateString]` and `[ValidateTimeString]` attributes.
- If invalid → redirect back to GET form.
- Date and time strings parsed by `DateTimeParserService.ConvertStrings(date, time)` using format `"dd-MM-yyyy h:mmtt"`. If parse throws → redirect back.
- `AppointmentsService.AddAsync(userId, salonId, serviceId, dateTime)` creates and saves an `Appointment` row with `Confirmed = null` (pending).
- No email sent (stub is a no-op).
- No check for existing bookings at the same slot.
- No check that the time falls within Charley's hours.
- Redirect to `Appointments/Index`.

**Step 5 — Customer's appointments list.**
`Appointments/Index` shows upcoming appointments (those with `DateTime.Date > DateTime.UtcNow.Date`)
as a table. Status shows "Pending" until a Manager manually acts.

**Step 6 — Manager confirmation (outside customer flow).**
A Manager-role user logs in, navigates to `Manager/Salons/Details/{salonId}`, and sees the
`AllAppointmentsBySalon` view component which shows all appointments for that salon with
Confirm/Decline buttons. These POST to `Manager/Salons/ConfirmAppointment` and
`Manager/Salons/DeclineAppointment`. The customer's Appointments/Index status badge then
changes to "Confirmed" or "Declined".

### What's broken or incomplete

| Issue | Location |
|---|---|
| Time slots are hardcoded 9AM–8:30PM; Charley's actual hours (weekdays 4–8PM, weekends 10AM–6PM) are not implemented anywhere. | `Views/Appointments/MakeAnAppointment.cshtml` |
| No availability check — the same slot can be booked multiple times. | `AppointmentsController.cs:113`, `AppointmentsService.AddAsync` |
| `Service` has no `DurationMinutes` field; there is no way to know when an appointment ends. | `Data.Models/Service.cs` |
| `Appointment.DateTime` is `System.DateTime` with no time-zone info, not `DateTimeOffset`. | `Data.Models/Appointment.cs:14` |
| Confirmation email is a no-op (`=> Task.CompletedTask`). | `BrevoEmailSender.cs:61-62` |
| Appointments always start in "Pending" state and require a Manager to manually confirm/decline — there is no auto-confirm path. | `AppointmentsService.AddAsync` |
| Booking flow entry point is `Salons/Details` — customer must find and navigate to the single salon before they can reach the booking form. | `Views/Salons/Details.cshtml:50` |
| `SalonId` is required on `AppointmentInputModel` — there is no route that bypasses the salon selection step. | `ViewModels/Appointments/AppointmentInputModel.cs:15` |

---

## 4. Multi-stylist / multi-salon assumptions

Every reference is listed by file and approximate line number.

### Data model layer

| File | Line | Assumption |
|---|---|---|
| `Data/BeautyBooking.Data.Models/Appointment.cs` | 25 | `SalonId` [Required] — every appointment is bound to a salon. |
| `Data/BeautyBooking.Data.Models/SalonService.cs` | 24 | `SalonId` [Required] — service availability and price are per-salon. |
| `Data/BeautyBooking.Data/Configurations/AppointmentConfiguration.cs` | 34 | Composite FK `(SalonId, ServiceId)` links Appointment to SalonService — an appointment is for a (Salon, Service) pair, not a Service alone. |

### Service layer

| File | Line | Assumption |
|---|---|---|
| `Services/BeautyBooking.Services.Data/Appointments/IAppointmentsService.cs` | 39 | `GetAllBySalonAsync(salonId)` — queries are scoped to a salon. |
| `Services/BeautyBooking.Services.Data/Appointments/IAppointmentsService.cs` | 62 | `AddAsync(userId, salonId, serviceId, dateTime)` — salonId is a required parameter to create an appointment. |
| `Services/BeautyBooking.Services.Data/Appointments/AppointmentsService.cs` | 47 | `GetAllBySalonAsync` filters by `x.SalonId == salonId`. |
| `Services/BeautyBooking.Services.Data/Appointments/AppointmentsService.cs` | 71–81 | `AddAsync` writes `SalonId` into the new Appointment. |
| `Services/BeautyBooking.Services.Data/SalonServicesServices/ISalonServicesService.cs` | 19 | `GetByIdAsync(salonId, serviceId)` — lookup requires both salon and service ids. |
| `Services/BeautyBooking.Services.Data/SalonServicesServices/ISalonServicesService.cs` | 34–42 | Both `AddAsync` overloads are designed to link services to multiple salons (or multiple salons to a service). |
| `Services/BeautyBooking.Services.Data/Salons/ISalonsService.cs` | 52 | `GetAllIdsByCategoryAsync(categoryId)` — returns many salon ids, used when adding a service to all salons in a category. |

### View model layer

| File | Line | Assumption |
|---|---|---|
| `Web/BeautyBooking.Web.ViewModels/Appointments/AppointmentInputModel.cs` | 15 | `SalonId` [Required] on the booking input form. |
| `Web/BeautyBooking.Web.ViewModels/Appointments/AppointmentViewModel.cs` | 21–28 | `SalonId`, `SalonName`, `SalonCityName`, `SalonAddress` are all projected and displayed. |

### Controller layer

| File | Line | Assumption |
|---|---|---|
| `Web/BeautyBooking.Web/Controllers/AppointmentsController.cs` | 72 | `MakeAnAppointment(string salonId, int serviceId)` — salonId is a route parameter. |
| `Web/BeautyBooking.Web/Controllers/AppointmentsController.cs` | 113 | `appointmentsService.AddAsync(userId, input.SalonId, input.ServiceId, dateTime)`. |
| `Web/BeautyBooking.Web/Controllers/SalonsController.cs` | entire file | Entire controller exists to browse and select from multiple salons. |
| `Web/BeautyBooking.Web/Areas/Manager/Controllers/SalonsController.cs` | 47, 53 | `ConfirmAppointment(id, salonId)` and `DeclineAppointment(id, salonId)` — salonId used to redirect back to salon detail after action. |
| `Web/BeautyBooking.Web/Areas/Administration/Controllers/SalonsController.cs` | 88–93 | `AddSalon` creates a Salon and auto-links all category services via `SalonServicesService.AddAsync`. |
| `Web/BeautyBooking.Web/Areas/Administration/Controllers/ServicesController.cs` | 62–63 | `AddService` fetches all salon ids in the category and links the new service to all of them. |

### View layer

| File | Line | Assumption |
|---|---|---|
| `Web/BeautyBooking.Web/Views/Salons/Index.cshtml` | entire file | Entire salon browse page — exists only because there are multiple salons to choose from. |
| `Web/BeautyBooking.Web/Views/Salons/Details.cshtml` | 50–54 | "book now" links carry `asp-route-salonId="@service.SalonId"`. |
| `Web/BeautyBooking.Web/Views/Appointments/MakeAnAppointment.cshtml` | 110 | `<input asp-for="@Model.SalonId" … hidden>` — salonId silently travels through the form. |
| `Web/BeautyBooking.Web/Views/Appointments/MakeAnAppointment.cshtml` | 138 | Cancel link goes back to `Salons/Details/{SalonId}`. |
| `Web/BeautyBooking.Web/Views/Appointments/CancelAppointment.cshtml` | 15–17 | Shows `SalonName` and `SalonCityName, SalonAddress`. |
| `Web/BeautyBooking.Web/Views/Appointments/Index.cshtml` | 78–79 | Table columns for Salon and Address. |
| `Web/BeautyBooking.Web/Views/Shared/Components/SalonServiceDetails/Default.cshtml` | 3–12 | Displays Salon and Address on the booking form. |
| `Web/BeautyBooking.Web/Views/Shared/Components/PastAppointments/Default.cshtml` | 44 | "book again" link includes `asp-route-salonId`. |

### Seeder layer

| File | Line | Assumption |
|---|---|---|
| `Data/BeautyBooking.Data/Seeding/CustomSeeders/SalonServicesSeeder.cs` | 37–50 | Loops over `dbContext.Salons` (plural) and assigns all services to each — designed for multiple salons. |

---

## 5. Existing IEmailService plumbing

### Interface

`Services/BeautyBooking.Services.Messaging/IEmailService.cs`

```csharp
public interface IEmailService
{
    Task SendEmailConfirmationAsync(ApplicationUser user, string callbackUrl);
    Task SendPasswordResetAsync(ApplicationUser user, string callbackUrl);
    Task SendEmailChangeConfirmationAsync(ApplicationUser user, string newEmail, string callbackUrl);
    Task SendBookingConfirmationAsync(Appointment appointment);
}
```

`SendBookingConfirmationAsync` takes the full `Appointment` entity (not a view model).

### BrevoEmailSender

`Services/BeautyBooking.Services.Messaging/Brevo/BrevoEmailSender.cs`

Implements both `IEmailSender` (ASP.NET Identity low-level interface) and `IEmailService`.

**Fully implemented methods:**
- `SendEmailConfirmationAsync` — HTML email with pink `#d946a8` branding, "Confirm my email" CTA button.
- `SendPasswordResetAsync` — same branding, "Reset my password" CTA button.
- `SendEmailChangeConfirmationAsync` — same branding, "Confirm new email" CTA button.

All three delegate to `SendCoreAsync(toEmail, subject, htmlBody)` which POSTs a JSON payload to
`https://api.brevo.com/v3/smtp/email` using `HttpClient` and throws `InvalidOperationException`
on a non-2xx response.

**Greeting helper:**
```csharp
private static string GetGreetingName(ApplicationUser user)
```
Returns `user.FirstName` if non-blank, otherwise the email prefix before `@`. This helper is
already wired into the three live emails and chunk 1.5 can reuse it directly.

**Stub — booking confirmation:**

`BrevoEmailSender.cs`, line 61–62:
```csharp
public Task SendBookingConfirmationAsync(Appointment appointment)
    => Task.CompletedTask;
```
This is an intentional placeholder (comment on line 60 says "Wired in when the booking feature
is built — intentional no-op stub"). It does not send any email.

### NullEmailService

`Services/BeautyBooking.Services.Messaging/NullEmailService.cs`

All four methods including `SendBookingConfirmationAsync` are no-ops. Used at startup when
`Brevo:ApiKey` is absent (development without secrets configured).

### BrevoSettings

`Services/BeautyBooking.Services.Messaging/Brevo/BrevoSettings.cs`

Three fields: `ApiKey`, `SenderEmail`, `SenderName`. Bound from config section `"Brevo"`.
At runtime the sender is configured as `{ email: settings.SenderEmail, name: settings.SenderName }`.
The existing emails go out as "Charley's Nails \<noreply@example.com\>", set in user secrets / environment.

### DI wiring (Startup.cs, lines 76–98)

```
if Brevo:ApiKey missing:
    → NullEmailService registered for both IEmailSender and IEmailService
else:
    → BrevoSettings bound from "Brevo" config section
    → BrevoEmailSender registered via AddHttpClient<BrevoEmailSender>()
    → IEmailService → BrevoEmailSender
    → IEmailSender  → BrevoEmailSender
```

### What chunk 1.5 needs to know

1. The stub signature is `Task SendBookingConfirmationAsync(Appointment appointment)` — the
   parameter is the entity, not a view model. The implementation will need to navigate to
   `appointment.User` and `appointment.Service` (and optionally `appointment.Salon`).
   At the call site in `AppointmentsController.MakeAnAppointment`, the entity is not returned
   from `AppointmentsService.AddAsync`, so either the service must return the new entity or
   the implementation must reload it with includes. This is a design decision for chunk 1.5.

2. `GetGreetingName` is a private static method on `BrevoEmailSender` — it is the established
   pattern for fallback name logic and should be reused or mirrored for the booking email.

3. Template style guide from existing emails: `<!DOCTYPE html>`, `<body>` with
   `font-family:Arial,sans-serif; color:#333333; max-width:600px; margin:0 auto; padding:24px`,
   `<h2 style="color:#d946a8;">Charley's Nails</h2>` header, CTA button with
   `background-color:#d946a8; color:#ffffff; border-radius:6px`.

---

*End of audit. No source files were modified during this investigation.*
