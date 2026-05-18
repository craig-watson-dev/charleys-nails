# Phase 1 Plan — Make the Booking Flow Work End-to-End

**Project:** Charley's Nails
**Phase:** 1 of 4 (see `Charley's Nails — Project Status and Booking Roadmap.docx` for full roadmap)
**Goal:** A customer can register, book a real appointment, and receive a branded confirmation email. Charley can see today's appointments in an admin view.
**Status:** Not started

---

## How to use this doc

Phase 1 is broken into seven chunks. Each chunk is one branch, one PR, mergeable on its own. Don't start the next chunk until the previous one is merged with tests passing and a manual click-through verified.

Mark chunks done by checking the box in the heading and adding the merge commit SHA. Acceptance criteria are the definition of done — if a box is unchecked, the chunk isn't ready to merge.

---

## Decisions to lock before chunk 1.2

These four answers shape everything downstream. Decide them in the planning chat, then record the answers here before starting chunk 1.2.

- [ ] **DateTimeOffset vs DateTime for appointment times.** Recommendation: `DateTimeOffset`. Decision: _____
- [ ] **Slot granularity** (every 15 / 30 / 60 min?). Decision: _____
- [ ] **Buffer between appointments** (0 / 5 / 10 / 15 min cleanup time?). Decision: _____
- [ ] **Nail art add-on handling** (one appointment with combined duration vs two back-to-back rows?). Decision: _____
- [ ] **Override mechanism for Phase 1** (default hours only, no overrides until Phase 2 Calendar sync — confirm). Decision: _____

---

## Chunk 1.1 — Audit (no code changes) [ ]

**Branch:** `docs/phase1-audit`
**Merge commit:** _____

Walk the existing Appointments area of BeautyBooking and produce a written audit. No code changes in this chunk — output is a markdown doc at `docs/phase1-audit.md`.

**Deliverable:** `docs/phase1-audit.md` answering:

1. What entities exist (Appointment, Service, Salon, Stylist, etc.) and their relationships
2. What controllers, Razor pages, and view components touch booking
3. What the current end-to-end booking flow does if a customer tries it today
4. Every reference to `StylistId` / `SalonId` / multi-stylist assumptions that we'll need to bypass or remove
5. What's already wired for `IEmailService` that we can reuse in chunk 1.5

**Acceptance criteria:**
- [ ] `docs/phase1-audit.md` committed
- [ ] Audit read end-to-end in browser (PR review)
- [ ] No code changes in this PR

---

## Chunk 1.2 — Single-stylist data model + seed [ ]

**Branch:** `feat/single-stylist-seed`
**Merge commit:** _____

Reshape the data and UI so the app reflects "one stylist, one salon, five services." No availability logic yet, no email yet.

**Scope:**
- Seed one Salon record ("Charley's Nails") via `SeedAsync` or equivalent
- Seed the five services with correct durations:
  - Manicure — 30 min
  - Gel manicure — 45 min
  - Pedicure — 60 min
  - Gel pedicure — 90 min
  - Nail art (add-on) — 30 min
- Hide salon picker in booking UI
- Hide stylist picker in booking UI
- Remove or hide unused multi-salon admin pages

**Acceptance criteria:**
- [ ] Customer navigating "Book an appointment" sees only the five services, no salon picker, no stylist picker
- [ ] Database has exactly one Salon and five Services after seed runs
- [ ] All existing tests pass
- [ ] At least one new test for the seeder
- [ ] Manual click-through documented in PR description

---

## Chunk 1.3 — Availability logic (pure, no UI) [ ]

**Branch:** `feat/availability-service`
**Merge commit:** _____

A standalone service class that computes available start times. This is pure logic — no UI, no HTTP, easy to unit-test exhaustively.

**Scope:**
- New service: `IAvailabilityService.GetAvailableSlotsAsync(DateOnly date, int serviceId)`
- Returns `IEnumerable<DateTimeOffset>` of valid start times
- Honors Charley's default hours: weekdays 4–8 PM, weekends 10 AM–6 PM
- Excludes time ranges blocked by existing appointments (including their duration)
- Respects the locked decisions on granularity and buffer
- No UI wiring yet — call sites come in chunk 1.4

**Acceptance criteria:**
- [ ] `IAvailabilityService` implemented
- [ ] Unit tests cover: empty day, fully booked day, partial day, edge case at start/end of working hours, weekday vs weekend, service durations that overflow end of day
- [ ] All tests pass

**Split-if-needed:** If this turns into a two-session job, split as 1.3a (default hours only, ignore existing bookings) and 1.3b (subtract existing bookings).

---

## Chunk 1.4 — Customer booking UI [ ]

**Branch:** `feat/booking-ui`
**Merge commit:** _____

Wire the UI to the availability service from 1.3. End-to-end booking creates an appointment row in the DB. Still no email — that's chunk 1.5.

**Scope:**
- Pick service → pick date → see available times from `IAvailabilityService` → confirm → appointment row created
- Confirmation page shows what was booked (read-only)
- Validation: can't book in the past, can't book outside hours, can't double-book a slot

**Acceptance criteria:**
- [ ] Logged-in customer can complete a booking
- [ ] New row appears in `Appointments` table with correct customer, service, start time, duration
- [ ] Attempting to book an already-taken slot fails gracefully
- [ ] At least one integration test covering the happy path
- [ ] Manual click-through documented in PR description

---

## Chunk 1.5 — Booking confirmation email [ ]

**Branch:** `feat/booking-confirmation-email`
**Merge commit:** _____

Wire `IEmailService.SendBookingConfirmationAsync(appointment)` with a branded HTML template matching the registration email's style. Triggered when an appointment is created in chunk 1.4's flow.

**Scope:**
- Implement `SendBookingConfirmationAsync` (currently a stub per the status doc)
- Branded HTML template — pink branding consistent with the registration email
- Includes: greeting with FirstName, service, date, time, duration, salon address (placeholder for now if not set), reschedule/cancel placeholder text (real links come in Phase 3)
- Hook into appointment creation in the booking flow
- Sent from `Charley's Nails <noreply@example.com>`

**Acceptance criteria:**
- [ ] Real Brevo email arrives in inbox after a test booking
- [ ] Email renders correctly in Gmail web and Gmail mobile
- [ ] Tests for the HTTP payload (mirroring `BrevoEmailSenderTests` pattern)
- [ ] Tests for the greeting-fallback logic (FirstName missing → email prefix)
- [ ] All tests pass

---

## Chunk 1.6 — Admin "today's appointments" view [ ]

**Branch:** `feat/admin-today-view`
**Merge commit:** _____

Charley logs in as admin, sees today's bookings in chronological order. Read-only — no cancel or reschedule yet (Phase 3).

**Scope:**
- New admin page or extends existing admin area
- Lists today's appointments: customer FirstName, service name, start time, duration
- Sorted by start time ascending
- Empty state ("No appointments today") if none
- Restricted to Admin role

**Acceptance criteria:**
- [ ] Admin user sees today's appointments after login
- [ ] Non-admin user cannot reach the page (returns 403 or redirects)
- [ ] Empty state renders correctly
- [ ] Sort order verified manually with multiple test bookings
- [ ] Integration test for the controller/page

---

## Chunk 1.7 — End-to-end verification + Phase 1 retro [ ]

**Branch:** `docs/phase1-retro`
**Merge commit:** _____

Final manual verification and a short retrospective doc to inform Phase 2.

**Scope:**
- Fresh end-to-end: register new customer → confirm email → book a manicure → receive booking email → log in as admin → see appointment in today's view
- Write `docs/phase1-retro.md` covering: what went well, what was harder than expected, what assumptions from this plan turned out wrong, recommendations for Phase 2

**Acceptance criteria:**
- [ ] End-to-end run completed in a clean environment (consider resetting the local DB)
- [ ] `docs/phase1-retro.md` committed
- [ ] All Phase 1 chunks merged before this PR

---

## Working pattern reminders

Carry over the discipline from PRs #4–7:

- Diagnose before designing. Use Claude Code to investigate state before proposing changes.
- Written plan before any Update/Write tool call.
- One feature per branch with `feat/...` or `fix/...` or `docs/...` naming.
- PR description with Summary + Why + Changes + Verification.
- Manual click-through before merge.
- Pause-and-review after each major step in long Claude Code sessions.
- Commit messages explain the *why*, not the *what*.

---

## Out of scope for Phase 1

Things that look like they belong here but don't:

- Google Calendar sync (Phase 2)
- 24-hour reminder emails (Phase 3)
- Reschedule/cancel links in emails (Phase 3)
- Customer-facing "my appointments" history page (Phase 5)
- Production deployment (Phase 4)
- Payment / deposits (Phase 5)

If one of these starts feeling necessary during Phase 1, stop and add a note here rather than expanding scope.
