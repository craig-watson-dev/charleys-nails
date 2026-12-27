# Style guide

## Buttons

Every button has square corners and a 2px solid border. One rule in `wwwroot/css/site.css` (section 10) sets this for `.btn`, `.button` and every `btn-brand-*` class, using two variables:

| Variable | Value |
|----------|-------|
| `--brandBorderWidth` | `2px` |
| `--brandRadius` | `0` |

To change the shape everywhere, change the variables. Do not set `border-width`, `border-radius` or the `border` shorthand on a button anywhere else.

### Which class to use

Use `btn` plus one of these. The text and border share the colour on a transparent background, and hovering fills the button with the colour and turns the text white.

| Class | Colour | Use for | Examples |
|-------|--------|---------|----------|
| `btn-brand-confirm` | Purple `#BA55D3` | The main action: save, submit, go ahead | Login, Save, Book Now, Download |
| `btn-brand-decline` | Charcoal `#404040` | Backing out, or the lesser action | Cancel, Logout, Remove, Delete (Personal data page) |
| `btn-brand-info` | Steel blue `#5594A5` | Neutral actions and navigation | Accept (cookie notice), Edit, Back to Appointments |
| `btn-brand-warning` | Amber `#D9A521` (hover `#B8881A`) | Risky actions that can be put right | Disable 2FA, Reset authenticator key |
| `btn-brand-danger` | Rose `#B85C5C` | Deleting something | Delete role |

`btn-brand-cancel` is the same rose. It is only for cancelling an appointment on the appointment details pages, where its colour matches the "Cancelled" status.

```html
<button type="submit" class="btn btn-brand-confirm">Save</button>
<a href="/" class="btn btn-brand-decline">Cancel</a>
```

### Other buttons

- `.button` is the solid purple "Book Now" button on the home page and in the footer, with text that slides on hover.
- The Roles pages also use Bootstrap's filled `btn-info` and `btn-secondary`. They get the same shape. Use a `btn-brand-*` class for new buttons.
- In the mobile menu, Login, Register and Logout are styled as menu links, without a border.

### Adding a colour

Add the class to `Brand.css` and set `border-color`, not `border`, so the shared shape still applies.
