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
