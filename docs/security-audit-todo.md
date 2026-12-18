# Security Audit & Cleanup Backlog

Source: read-only investigation of the parked branch `fix/security-and-nullref`
(commit `fdc5ad2`, authored 2026-05-14). That branch forked from **before** the
Phase 1 refactor and is **not mergeable** — merging it would revert Category
removal, Mapperly, migrations, etc.

**How to action these:** do NOT merge or cherry-pick from `fix/security-and-nullref`.
Use it only as a *reference* (`git show fdc5ad2 -- <path>`) and **re-implement each
fix by hand on current `main`**, adapted to the current refactored code. Each fix =
its own branch + PR + browser verification.

Keep the `fix/security-and-nullref` branch until every applicable finding below is
ported and merged. Then delete it (`git branch -D fix/security-and-nullref`).
As of PR #54, all original findings are ported; L-1/L-2/L-5 captured as
backlog. The branch may now be deleted.

---

## Status

| ID | Finding | Severity | Status |
|----|---------|----------|--------|
| H-2 | Global anti-forgery (CSRF) filter | High | ✅ DONE — PR #36 (`775c9bd`) |
| C-1 | IDOR: appointment actions lack ownership check | Critical | ✅ DONE — PR #44 (`fadac60`) |
| C-2 | Rating guard trusts POST body, not DB | High | ✅ DONE — PR #44 (`fadac60`) |
| H-1 | Manager actions lack salon-ownership check | High | ✅ DONE — PR #44 (`808dbe4`, `d389426`) |
| C-3 | Rating average formula is wrong | Medium | ✅ DONE — PR #46 (`7cfd66d`) |
| H-3 | Hardcoded seed credentials in source | High (prod) | ✅ DONE — PR #48 (`38fa50b`) |
| H-4 | File upload only checks content-type header | Medium | ✅ DONE — PR #54 (`481b335`) |
| H-5 | Weak password policy | Medium | ✅ DONE — PR #48 (`8795afe`) |
| M-1 | Missing null guards in 5 service methods | Medium | ✅ DONE — PR #51 (`cc87335`) |
| M-2 | `AsNoTracking` on read-only queries | Low | Partially done in Phase 1 |
| M-3 | Pagination count ignores active filter | Low | ✅ DONE — PR #52 (`84df009`) |
| M-4 | `SeededSalonIdPrefix` magic-string constant | Low | ✅ DONE — PR #50 (`0e991bd`) |
| M-5 | Null guards missing in DeleteAsync (both services) | Low | ✅ DONE — PR #57 (`629e497`) |
| M-6 | Blog `sortId` param misnamed — filters, doesn't sort | Low | ✅ DONE — PR #63 (`5cd1cbb`) |
| T-1 | AvailabilityServiceTests date-dependent failures | Low (test debt) | ✅ DONE — PR #64 (`a5c3f96`) |
| L-2 | Salon creation doesn't validate CityId/ServiceId FK exists | Low | ✅ DONE — PR #58 (`ee3eafa`) |
| L-5 | ValidateImageFileAttribute conflates required with valid; allowlist narrower than H-4 | Low | ✅ DONE — PR #56 (`abad683`) |
| L-1 | Misc argument/null guards (likely covered by M-1/M-5) | Low | ✅ DONE — covered by M-1/M-5 (verified, no port needed) |

---

## Serious cluster (do first)

### C-1 — IDOR on appointment actions (Critical)
`AppointmentsController` actions act on appointments without verifying the logged-in
user owns them. Re-fetch the appointment from the DB and compare its `UserId` to the
current user (`GetUserId(User)`); return `Forbid()` on mismatch. Applies to:
- `RatePastAppointment` (GET) — check `viewModel.UserId` vs current user.
- `DeleteAppointment` (POST) — fetch + ownership check before delete.
- `RateSalon` (POST) — re-fetch appointment from DB; ownership check.
Requires: `UserId` on `AppointmentViewModel` / `AppointmentRatingViewModel`.

### C-2 — Rating guard from DB, not form (High)
`RateSalon` reads `IsSalonRatedByTheUser` from the **submitted form** — user-controlled,
so a user can post `false` and rate repeatedly. Fix: re-fetch from DB and check
`appointment.IsSalonRatedByTheUser`; source `SalonId` from DB too, not the form body.
(Pairs naturally with C-1 — same controller, same re-fetch.)

### H-1 — Manager salon-ownership check (High)
`Areas/Manager/SalonsController` POST actions — `ChangeServiceAvailableStatus`,
`ConfirmAppointment`, `DeclineAppointment` — don't verify the manager owns the salon.
Any Manager-role user could act on a salon they don't own. Fix: inject `userManager`,
fetch salon by id, check `salon.OwnerId == GetUserId(User)` → `Forbid()` otherwise.
Requires: `OwnerId` on `SalonSimpleViewModel`. (Low real-world risk today — single
salon, single manager — but a latent hole.)

**Resolution (PR #44):** `IsOwnedByAsync` added to `ISalonsService`/`SalonsService`;
`UserManager` injected into Manager `SalonsController`; all three POST actions guarded.
Commits: `808dbe4` (controller/service), `d389426` (seeder).

**Seeder side-effect surfaced by this fix:** The seeded salon had `OwnerId = NULL` —
`SalonsSeeder` never assigned an owner. `SalonsSeeder` now looks up the manager account
by `SalonManagerEmail` and assigns `OwnerId` on creation. Existing dev DB patched via
`sqlcmd`.

---

## Medium / lower tier

### C-3 — Rating average formula (Medium)
`SalonsService.RateSalonAsync` uses `(oldRating + rateValue) / newRatersCount` — wrong
after the first rating. Correct weighted average:
`(oldRating * oldRatersCount + rateValue) / newRatersCount`. One-line fix, quick win.

**Resolution (PR #46):** Numerator corrected to `oldRating * oldRatersCount + rateValue`
(`commit 7cfd66d`). Verified in browser: a 3rd rating now computes the correct weighted
average (2.50 → 3.00 across 3 votes); the old formula would have produced 2.17.

### H-3 — Move seed credentials out of source (High for prod)
`GlobalConstants.AccountsSeeding` holds `Password = "123456"` and the admin/manager/user
emails in source. Move to `IConfiguration["SeedAccounts:*"]`; `AccountsSeeder` reads
from config. Also fix the seeder's identity check to `FindByEmailAsync(email) != null`.
**Coupled with H-5** — see note.

**Coordination note (H-1 seeder):** When H-3 moves seed credentials to `IConfiguration`,
the `SalonsSeeder` owner lookup — currently reading
`GlobalConstants.AccountsSeeding.SalonManagerEmail` — will also need to read the manager
email from config.

**Resolution (PR #48):** `GlobalConstants.AccountsSeeding` credentials removed from source;
`AccountsSeeder` reads `SeedAccounts:*` from `IConfiguration`. `SalonsSeeder` updated to
read manager email from config as well. Seeder identity check updated to `FindByEmailAsync`.

**Fresh-clone setup:** A new clone must run:
```
dotnet user-secrets set "SeedAccounts:Password" "<your-password>" --project "Web\CharleysNails.Web"
```
and must add the `SeedAccounts` email keys to `appsettings.Development.json`, or the
seeders throw by design (loud `??` throw guard).

### H-4 — File upload magic-byte validation (Medium)
Image uploads only check the (spoofable) content-type header. Add an `ImageFileValidator`
that checks extension allowlist AND the first ~12 bytes for real JPEG/PNG/GIF/WebP magic
bytes. Apply in `BlogPostsController.AddBlogPost` and `SalonsController.AddSalon`.
(The old branch also applied it to `CategoriesController` — moot, Categories gone.)

**Resolution (PR #54):** Added ImageFileValidator (Web/Helpers) checking an extension allowlist plus
JPEG/PNG/GIF/WebP magic bytes; applied in Administration AddBlogPost and
AddSalon after the ModelState check. Verified in browser (real JPG accepted,
text-file-renamed-.jpg rejected).

### H-5 — Strengthen password policy (Medium)
`IdentityOptionsProvider`: require digit/lowercase/uppercase/non-alphanumeric, length 10,
unique chars 4. **Must land WITH H-3** — otherwise the seeded `"123456"` password fails
the new policy and seeding breaks on a fresh DB.

**Resolution (PR #48):** `IdentityOptionsProvider` updated with all four character-class
requirements, minimum length 8, unique chars 4. Landed together with H-3 so the
stronger policy is satisfied by the new config-driven seed password.

### M-1 — Null guards (Medium)
Add null checks after fetch (throw `InvalidOperationException`, not NRE) in:
`AppointmentsService.ConfirmAsync` / `DeclineAsync` / `RateAppointmentAsync`,
`SalonsService.RateSalonAsync`, `SalonServicesService.ChangeAvailableStatusAsync`.

**Resolution (PR #51):** Added null guards after the `FirstOrDefaultAsync` fetch in all
5 methods (`AppointmentsService.ConfirmAsync` / `DeclineAsync` / `RateAppointmentAsync`,
`SalonsService.RateSalonAsync`, `SalonServicesService.ChangeAvailableStatusAsync`), each
throwing `InvalidOperationException` when the entity is not found.

### M-3 — Pagination count respects filter (Low)
`BlogPostsService.GetCountForPaginationAsync` should take an optional filter param and
apply it, so paging counts match the filtered list.

**Resolution (PR #52):** `GetCountForPaginationAsync` now takes `int? sortId` and applies
the same `Where` filter as `GetAllWithPagingAsync`, so counts match the filtered list.
Interface, controller call site, and test updated.

### M-4 — Seeded-salon-id constant (Low)
Replace the magic string `"seeded"` in `Admin/SalonsController.DeleteSalon` with a
`GlobalConstants` constant (`SeededSalonIdPrefix`).

**Resolution (PR #50):** Extracted the `"seeded"` literal to
`GlobalConstants.SeededDataCounts.SeededSalonIdPrefix`; `SalonsSeeder` and the admin
`SalonsController` both reference the constant.

### M-5 — Null guards in DeleteAsync (Low)
`AppointmentsService.DeleteAsync` and `SalonsService.DeleteAsync` both call
`FirstOrDefaultAsync` then pass the result directly to `Delete()` without a null check —
the same pattern M-1 addressed in other methods. Add the same `InvalidOperationException`
guard to both `DeleteAsync` methods.

**Resolution (PR #57):** Added the same InvalidOperationException null guard from
M-1 to DeleteAsync in both AppointmentsService and SalonsService, before the
Delete() call.

### M-6 — Blog `sortId` param misnamed (Low)
`BlogPostsService.GetAllWithPagingAsync` and `GetCountForPaginationAsync` accept a
parameter named `sortId` that actually filters to a single post by id rather than
sorting. Clarify intended behavior: either rename to `filterPostId` to match what it
does, or implement real sort-order logic. Surfaced during M-3.

**Resolution (PR #63):** Renamed `sortId` to `filterPostId` in `IBlogPostsService`,
`BlogPostsService`, `BlogPostsController`, `LatestBlogPosts/Default.cshtml`,
and the test TODO comment. Pure rename — no logic changed.

### T-1 — AvailabilityServiceTests date-dependent failures (Low / test debt)
`AvailabilityServiceTests` fail due to weekend/weekday slot math tied to the current
date (likely via `DateTime.Now` / `PacificClock`). Pre-existing, unrelated to recent
fixes. The failing count is **not stable** — observed 11 failures around midday and 13
late at night (late runs return empty slot collections for everything), which reinforces
why this must be made deterministic. Fix: inject a fixed clock or stub `PacificClock`
in tests so slot expectations are deterministic regardless of when the suite runs.

**Resolution (PR #64):** Extracted `ISystemClock` interface; promoted `PacificClock`
from static to instance class; injected clock into `AvailabilityService`. Added
`FakeClock` pinned to 2026-05-22 in test project; registered in `BaseServiceTests`.
Fixed `PastDate_ReturnsNoSlots` and `Today_ReturnsOnlyFutureSlots` to use injected
clock. All 49 tests pass deterministically.

### L-1 — Misc guards (Low)
The parked branch (`fdc5ad2`) bundled assorted argument/null guards under
"L-1". Most likely already covered by the M-1 and M-5 null-guard work. Action:
diff the parked branch's service changes against current main to confirm
nothing distinct remains; close if covered.

**Resolution:** Verified against parked branch fdc5ad2. Its guard changes were
already shipped under M-1 (SalonServicesService.ChangeAvailableStatusAsync) and
M-5 (the DeleteAsync methods). The remaining parked-branch service edits were
AllAsNoTracking() conversions belonging to M-2, not null guards. No distinct
L-1 work remained, so this is closed as covered.

### L-2 — FK validation on salon creation (Low)
AddSalon trusts the submitted CityId (and the service link trusts ServiceIds)
without confirming they exist. Normal users can't submit bad ids (dropdown is
DB-populated) but a crafted POST could create a salon pointing at a
non-existent city. The parked branch added CitiesService.GetByIdAsync<T> as
the building block. Action: validate CityId exists before AddAsync; Forbid or
model-error otherwise.

**Resolution (PR #58):** Added CitiesService.ExistsAsync(int id); AddSalon now
verifies the submitted CityId exists before creating the salon, adding a model
error and repopulating the Cities dropdown on failure. ServiceId is not validated
because services come from GetAllIdsAsync (not user-submitted) on this flow.

### L-5 — ValidateImageFileAttribute cleanup + allowlist parity (Low, pairs with H-4)
The attribute currently extends RequiredAttribute and rejects null, so it
doubles as a [Required] check — which makes the AddBlogPost/AddSalon default-
image fallback (GlobalConstants.Images.*) dead code. It also only allows
JPG/PNG, narrower than H-4's validator (JPG/PNG/GIF/WebP). The parked branch
(fdc5ad2) fixed both: change base to ValidationAttribute, treat null as valid
(add separate [Required] where mandatory), and widen content types to match
H-4. Action: port that change so the two validation layers agree.

**Resolution (PR #56):** ValidateImageFileAttribute changed from RequiredAttribute
to ValidationAttribute; a null file is now treated as valid (requiredness handled
by a separate [Required], added to SalonInputModel; BlogPostInputModel already had
one). Content-type allowlist widened to JPG/PNG/GIF/WebP to match the H-4
ImageFileValidator, so the two validation layers agree. Verified in browser: GIF
and WebP now accepted; blank still rejected as required; evil.jpg still rejected.

### NOTE-1 — wwwroot/Images upload artifacts (housekeeping)
Uploaded images are written to wwwroot/Images with GUID names; test uploads
leave files there showing as untracked in git. Decide whether to gitignore
uploaded files in that folder so runtime uploads aren't accidentally committed.

---

## Suggested priority order

1. **C-3** — rating formula (one-liner, quick win, currently miscomputing ratings)
2. **C-1 + C-2** — appointment IDOR + rating guard (same controller, do together)
3. **H-1** — manager ownership
4. **H-3 + H-5** — credentials to config + password policy (coupled, do together)
5. **H-4 + M-1** — magic bytes + null guards
6. **M-3, M-4** — minor cleanups
7. Delete `fix/security-and-nullref` once all the above are merged.

---

## Non-security: Manager area styling parity

The Manager area pages (`Areas/Manager/Views/...`) have styling inconsistencies vs the
Admin area. Goal: make the Manager experience visually match the Admin experience
(layout, nav, tables, buttons, spacing). Needs its own investigation comparing the
Manager layout/partials against the Admin equivalents to find the specific gaps.
Separate chunk from the security work — its own branch/PR.

**Resolution:** Resolved in the `admin-dashboard-banner` PR. Manager pages now
match Admin: nav, banner, table styling, buttons, and spacing.

---

## Other queued work (from session kickoff, for reference)

- ~~Cities → real address + Google Map after booking confirmation~~ — done: real address seeded; map shows on Appointments/Index when the customer has a confirmed upcoming appointment.
- Pre-launch email gates: Brevo SPF/DKIM/DMARC, branded sender, drop "(dev)" marker,
  monitored reply-to mailbox (charley@example.com), set `Brevo:ReplyToEmail`.
- Gel Pedicure carousel image (currently shares the plain Pedicure image).
- Phase 2: Google Calendar sync, real UTC storage (retire PacificClock), revisit the
  `AddDays(-1)` validator buffer.

### Manager/Salons/Details — paginated, searchable, sortable Appointments table

Enhance the Appointments list on the Manager Salon Details page
(`Areas/Manager/Views/Salons/Details.cshtml`):

1. Pagination — 10 records per page.
2. Filter by Status (enum: Pending / Confirmed / Past / Declined) — dropdown, not free text.
3. Search by client email — partial match (Contains).
4. Sort by DateTime column (asc/desc toggle; default DateTime desc).
5. Sort by Client column.
6. Sort by Service column.

**Design notes:** Implement server-side (skip/take, WHERE, ORDER BY) so it
scales past the 154 seeded rows and pagination reflects the filtered/sorted
set. Behaviors must compose — a new search/filter resets to page 1; active
sort persists across pages; filters persist across sort. Carry state via
query string (?page=&status=&q=&sortBy=&sortDir=). Reuse the existing Admin
pagination pattern (see git history: fix/m3-pagination-count-filter) for
consistency. One chunk = one branch = one PR (suggested feat/manager-appointments-table).

- Banner grows on scroll — CONFIRMED CAUSE, low priority. Affects customer
  pages with the cookie-consent bar still showing (Salons, Blog, Appointments);
  NOT Admin/Manager (no cookie bar there). Root cause: _CookieConsentPartial
  is an in-flow bar (~56px) that pushes .home down, but the header
  (position:absolute, anchored to document top) does NOT move with it — so
  .home's padding-top:170px decouples from the header and the banner shows a
  gap on scroll. Disappears once the cookie bar is dismissed. Fix belongs with
  the nav redesign (restructure header placement + .home padding together, and
  account for the cookie bar's offset). Do NOT patch piecemeal — moving the
  header to a sibling was tried and made it worse.
