# Schema Decisions

A record of deliberate data-model decisions and the reasoning behind them. Unlike the refactor backlog, entries here are settled, not to-do items. The point is to capture *why*, so intentional choices aren't mistaken for accidents or "fixed" later.

## One salon, forever
The app serves a single salon and will never have a second. This permanent simplifying assumption licenses deleting all multi-salon machinery and collapsing relationships that only existed to support multiple salons. Charley is also the sole technician, so appointments carry no staff/technician assignment — "who performs the service" is always Charley.

## SalonServices collapsed into Services
With one salon, the Services-to-Salon relationship is no longer many-to-many, so the SalonServices join table was pure indirection. Price and IsAvailable moved directly onto Services, and Appointments now references ServiceId directly instead of SalonServiceId.

## IsDeleted and IsAvailable are separate columns on Services
They answer different questions and are not interchangeable:
- IsDeleted = soft-delete. The record no longer exists; the row is kept only so historical appointments don't break their foreign key. A one-way state.
- IsAvailable = bookable toggle. The service fully exists and is managed normally, but is temporarily not offered. A routine, reversible operational switch.
A service can be IsDeleted = false and IsAvailable = false at the same time ("exists, just paused"), which is why one column cannot stand in for the other.

## Services.Price is decimal(6,2)
Intentional, not the EF Core default of (18,2). A ceiling of 9999.99 is a deliberate domain constraint: no nail service will ever reach four figures. The narrower type documents that constraint in the schema itself.

## Ratings/reviews live on Service, not Salon
A rating is about the specific service received, not the salon as a whole. Ratings are keyed to AppointmentId (unique — one rating per appointment), and Services carries the denormalized AverageRating and ReviewCount aggregates.

## AppointmentStatuses is a lookup table, not an enum or string column
Appointment.AppointmentStatusId is an int FK to a dbo.AppointmentStatuses lookup row (with Name, Description, IsTerminalStatus, DisplayOrder). The entity never stores a status string.
Status names are centralized in GlobalConstants.AppointmentStatuses and resolved to the lookup row's Id by querying AppointmentStatus.Name at runtime, rather than caching seeded Ids. This is deliberate: the name is the stable contract; the Id is a seeding implementation detail. Reads filter on the joined AppointmentStatus.Name; writes set the int FK. No bare status string literals exist in the Services layer.

## BlogPosts.Author is an FK (AuthorId) to Users.Id
Authorship references the real user account rather than a free-text name, so author display can't drift from the account record. Consistent with the FK pattern used elsewhere.
