# Phase 1 Retrospective — Charley's Nails

**Phase:** 1 of 4 — Make the booking flow work end-to-end
**Status:** Complete. A customer can register, confirm their email, book a real
appointment with the nail-art add-on, receive a branded confirmation email, and
Charley can see the booking in the admin "today/by-date" view.

This doc records what went well, what was harder than expected, where the plan's
assumptions turned out wrong, and what Phase 2+ should carry forward.

---

## End-to-end verification (chunk 1.7)

Verified manually in the browser with a brand-new customer account ("Testy"),
keeping existing test data in place:

1. Register a new customer — succeeds; registration confirmation email sends.
2. Confirm the account and log in — works (dev mode also offers a direct
   confirm link for faster testing).
3. Book a Pedicure + nail art for a future date — slot grid populates, booking
   is created, confirmation page shows correct service/date/time/add-on/salon.
4. Booking confirmation email arrives with correct details: service, date,
   time, duration (90 min = 60 Pedicure + 30 nail art), and salon address.
5. Admin logs in, navigates to the booking's date — the appointment appears
   with the right time, service, nail-art flag, and computed duration.

The full chain works for a first-time user. The booking flow, availability,
add-on duration math, email templates, and the admin view all behave correctly.

---

## What went well

- **One chunk = one branch = one PR held up.** Every change this phase shipped as
  its own reviewable PR with a written verification note. History reads clearly.
- **Investigate-before-change discipline paid off repeatedly.** Mapping references
  before deleting the old admin Index view, and tracing the timezone bug before
  touching code, prevented dead links and wrong fixes.
- **Browser verification caught what tests and code review missed** (see below).
  This was the single most valuable habit of the phase.
- **The availability/add-on logic is solid.** Slot generation, the 10-minute
  buffer, and nail-art duration all computed correctly in live testing.

---

## What was harder than expected

- **"Build passing" did not mean "it works," and "it works" did not mean "it's
  deployed."** This theme recurred all phase. The compiler and unit tests were
  necessary but never sufficient; the real gate was always a live click-through.

- **Stale-build trap (IIS Express DLL lock).** Several correct fixes appeared
  broken in the browser because IIS Express held the output DLLs locked, so the
  running app kept executing old code while the build "succeeded" on the changed
  projects in isolation. This bit the ownership security fix and the timezone fix
  multiple times each. The reliable fix: fully stop the app (and exit any lingering
  IIS Express) before rebuilding, then confirm the *behavior* changed in the
  browser — not just that it compiled.

- **Email lands in Junk.** Both registration and booking emails delivered, but
  Outlook filed them as spam. Cause: Brevo sends from a shared subdomain
  (`...@<id>.brevosend.com`) that doesn't match the Charley's Nails brand and
  isn't authenticated for the domain. Not a code bug — a deliverability/config gap.

---

## Plan assumptions that turned out wrong

- **"The `AddDays(-1)` date-validator buffer is just an off-by-one to tidy up."**
  Half right. The validator buffer *was* intentional (it absorbs UTC/Pacific date
  skew so same-day bookings aren't falsely rejected) and correctly defers to
  Phase 2. But browser testing revealed a *separate, live* bug it masked: the
  availability service and submit guard compared real UTC against "fake-UTC"
  (Pacific-local clock labeled +00:00) slot times, so **today never showed any
  availability** — customers literally could not book same-day. Fixed in Phase 1
  via a `PacificClock` helper that makes the "now" comparison consistent. The
  initial "intentional, defer it" read would have shipped a broken same-day flow.

- **"The ownership check is missing on one page (BookingConfirmed)."** It was
  missing on *four* public actions — BookingConfirmed, CancelAppointment,
  DeleteAppointment, RatePastAppointment — and DeleteAppointment (the worst) let
  any logged-in user delete another customer's booking. Scope expanded mid-chunk
  once live testing confirmed the leak. All four now return 404 for non-owners.

- **Repo hygiene assumptions.** Build-generated minified bundles and line-ending
  normalization caused recurring churn that wasn't anticipated in the plan; cleaned
  up via `.gitattributes` and `.gitignore` fixes.

---

## Carried forward / recommendations

### Email infrastructure (Phase 4 / pre-launch — these cluster together)
- **Authenticate `example.com` as a Brevo sending domain** (SPF, DKIM,
  DMARC) and send from a real branded address (e.g. `noreply@example.com`)
  instead of the `brevosend.com` shared subdomain. This is what stops emails
  going to Junk.
- **Drop the "(dev)" sender-name marker in production.** The dev environment
  correctly tags the sender "Charley's Nails (dev)"; production must use the
  clean name.
- **Wire the monitored reply-to inbox.** Reply-to code is already in place
  (inert until configured): provision/forward `charley@example.com`, give
  the monitoring person access, then set `Brevo:ReplyToEmail` in user-secrets /
  deploy config and send a live reply-test.

### Timezone (Phase 2)
- The app uses a "fake-UTC" convention (Pacific wall-clock labeled +00:00).
  `PacificClock` is a deliberate Phase 1 stopgap that makes "now" comparisons
  consistent with that convention. Phase 2 (Google Calendar sync) should
  introduce **real UTC storage + IANA timezone conversion** and delete the
  stopgap. The date-validator `AddDays(-1)` buffer should be revisited at the
  same time.

### Not yet verified
- **Fresh-clone seeding.** The seeder was changed to seed North Vancouver + the
  four services, but has only been observed against an already-seeded database.
  A clean-DB run (or fresh clone) should be verified before the Phase 4 deploy.

### Process
- Keep the **stop-app → rebuild → verify-in-browser** ritual for anything that
  touches running behavior; the DLL-lock trap will otherwise keep masking changes.
- When resuming the AI coding agent, **ground it on `docs/PHASE1_PLAN.md`** rather
  than letting it reconstruct state from memory — it loaded stale context
  (wrong chunk numbers, wrong default branch) on at least one resume this phase.

---

## Phase 1 chunk ledger

| Chunk / item | Status | PR |
|---|---|---|
| 1.1 Audit | Done | (early) |
| 1.2 Single-stylist data model + seed | Done | (early) |
| 1.3 Availability logic | Done | (early) |
| 1.4 Customer booking UI | Done | #15, #17, #18, #19 |
| 1.5 Booking confirmation email | Done | #21 |
| 1.6 Admin today view | Done | #22 |
| Cleanup: line-endings | Done | #23, #24 |
| Cleanup: seed + dead view | Done | #25 |
| Security: appointment ownership (4 actions) | Done | #26 |
| Fix: same-day booking timezone | Done | #27 |
| Docs: plan sync | Done | #28 |
| Email reply-to (staged, inert) | Code done | #29 |
| 1.7 End-to-end verification + retro | Done | (this PR) |

**Pre-launch gates remaining (not Phase 1 code):** Brevo domain authentication +
branded sender, drop "(dev)" marker, live reply-to mailbox + verification,
fresh-clone seeding check.