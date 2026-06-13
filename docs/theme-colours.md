## Locked architecture decision: how colour is managed

Two-layer CSS custom properties, defined in Brand.css. Colour is centralized LOGICALLY via variables, NOT by physically relocating rules into Brand.css (relocation would split selectors like .heading-banner-image across files and shred layout).

### Layer 1 — raw palette (named by what they ARE), in Brand.css :root
--purple #BA55D3, --purple-dark #330033, --charcoal #404040, --grey #838383, --steel-blue #5594A5, --amber #D9A521, --tomato #FF6347, --salmon #ffa07f

### Layer 2 — semantic roles (named by what they DO), in Brand.css :root
e.g. --brand-primary, --banner-bg, --banner-text, --body-text, --link-accent, --btn-confirm-bg, --btn-warning-bg — each pointing at a palette colour.

### Every other rule references roles via var(), staying in its OWN file
Example: .heading-banner-image stays in HeroBannerPartial.css with its layout, but background: var(--banner-bg). The banner's brand colour is then controlled from Brand.css without moving the structural rule.

### Themes = body classes that REASSIGN roles (not literals)
body.theme-coral { --brand-primary: var(--tomato); --banner-bg: var(--salmon); --banner-text: var(--charcoal); }
body.theme-dark { ... }
Switching theme = one class on <body>; all colours re-derive; contrast relationships preserved because they're expressed as roles.

### What Brand.css owns
Reusable brand-identity tokens & components: the colour palette + roles + theme classes; btn-brand-* classes; the animated .button CTA family; badge-brand-* classes; pagination brand colours.
NOT in Brand.css: layout/structure, typography base, one-off page styling — those stay in their own files and call var().

### Migration sequence
1. Colour audit — catalogue every hex/rgb literal across ALL css; classify brand / semantic-keep / orphan-delete (deletes unused colours en route).
2. Define the two-layer variables in Brand.css.
3. Replace literals with var() in place, one CSS file per commit, browser-verify (looks identical).
4. Add theme classes + toggle — dark mode + the 4 colour themes become small additions.

## Candidate coral theme (Craig likes these)
- Tomato #FF6347, Salmon #ffa07f
- Currently orphan link styling (p a:active / p a:hover). Promote into named palette when themes are built. Decide then: coral as primary brand colour, or link/accent only.
