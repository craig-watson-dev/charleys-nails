# Refactor Backlog

## DECIDED: camelCase all custom brand-component classes (run AFTER Administration demolition)
Convention being established: camelCase = project-owned classes; hyphens = framework (Bootstrap) classes. The -brand- hyphenated names are being converted to camelCase to mark clear ownership.

Rename (lockstep CSS definition in Brand.css + every markup usage + any JS coupling):
- btn-brand-confirm  -> btnBrandConfirm
- btn-brand-decline  -> btnBrandDecline
- btn-brand-info     -> btnBrandInfo
- btn-brand-warning  -> btnBrandWarning
- badge-brand-confirmed -> badgeBrandConfirmed
- badge-brand-declined  -> badgeBrandDeclined
- badge-brand-pending   -> badgeBrandPending

Sequencing: MUST run after the Administration-area demolition (demolition deletes many button/badge usages on duplicate Admin views; renaming them first = throwaway work). Rename each usage once, on surviving pages only.

Scope note: ~23 customer/Identity button usages (from PR #145) + ~20 Admin-area buttons (post-demolition survivors only) + all badge usages + 7 Brand.css definitions. Wide but mechanical, same lockstep pattern as prior renames. All 7 classes in ONE coordinated pass — never half-and-half (consistency is the rule).

## Other pending hyphenated renames (separate from brand components)
- star-rating -> starRating (JS coupling: rating-static.js)
- manage-layout-container -> manageLayoutContainer
- dev-login / #dev-panel -> PENDING DECISION: are these dev-only login scaffolding? If env-gated/dev-only, STRIP before open-sourcing rather than rename. Check Login.cshtml for environment gating.
- Redo hyphenated-class audit with FULL scope (all CSS files for definitions + all .cshtml for usage, reconciled) — earlier audit only scanned site.css/responsive.css and missed text-brand.

## ARCHITECTURAL ASSUMPTION (locked): Charley's Nails has ONE salon, forever
The app serves a single salon and will never have a second. This is a deliberate, permanent simplifying assumption. It licenses deleting all multi-salon machinery:
- Add Salon / Delete Salon — cruft, never used (deleting the only salon would break the app). To be removed.
- "List all salons" Admin index — pointless for one salon. To be removed.
- Cities feature — multi-salon directory concept, slated for full removal (already on backlog).
- Admin SalonsController as a whole — its only non-cruft action (EditSalon) is already done better, with an ownership check, by Staff SalonsController. To be deleted after the Salon-edit consolidation below.

## DECIDED: Salon editing — one shared Staff Edit page, role-differentiated fields
There is ONE salon Edit page (Staff area, reachable by both Administrator and Manager — already the case). Field-level edit permissions:
- Administrator can edit: Salon image, Name, Address, contact Phone, contact Email (all fields)
- Manager (SalonManager) can edit: contact Phone, contact Email ONLY
Implementation requirements:
- UI: render Admin-only fields (image, name, address) inside an @if (User.IsInRole(Administrator)) block; phone + email always shown.
- SECURITY (critical): the POST action MUST re-check the role server-side and ignore/not-persist the admin-only fields when the user is a Manager. UI hiding is cosmetic only — a Manager must not be able to change name/address/image via a crafted POST. Server-side enforcement is the real boundary.
- NEW capability: image upload on Edit does not exist today (image was only ever set in Admin AddSalon, which is being deleted). Must be added to Staff Salons Edit (Admin-only).

## Salon-portion sequencing
1. Add image-upload + Admin-only field gating to Staff Salons Edit (UI + server-side role enforcement). The capability gain, done FIRST.
2. THEN delete the entire Admin SalonsController + its Salons views (Index, AddSalon, EditSalon) as multi-salon cruft — after verifying zero live inbound nav references.

## TO VERIFY once Web project is reloaded
Confirm the connection string is read independently by both paths rather than one depending on the other:
- Runtime path: Web's Program.cs / DI registration (AddDbContext) reading configuration normally.
- Design-time path: Data/CharleysNails.Data/DesignTimeDbContextFactory.cs reading via AddUserSecrets<T>() for `dotnet ef` tooling.
Both should resolve to the same secrets.json connection string value, but neither should be wired through the other.

## Schema-decisions doc — entries to write later
- AppointmentStatuses deliberately OMITS soft-delete (IsDeleted/DeletedOn): it is a fixed, closed lookup table of five permanent rows that application logic depends on, not user-deletable content. Soft-deleting a status row would orphan every appointment pointing at it via the global query filter. The absence of these columns is an intentional decision, not an oversight.
- AppointmentStatuses also deliberately carries NO audit timestamps (CreatedOn/ModifiedOn) and inherits no base class: it is a pure static reference table, seeded once, never user-edited. Bare-by-design.
