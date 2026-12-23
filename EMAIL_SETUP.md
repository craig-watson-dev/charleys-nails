# Email Setup — Charley's Nails

Transactional email is sent via [Brevo](https://www.brevo.com) (free tier: 300 emails/day).
The provider is isolated in `Services/CharleysNails.Services.Messaging/Brevo/BrevoEmailSender.cs`.
Swapping providers means replacing that one class and updating the DI registrations in `Program.cs`.

---

## 1. Create a Brevo account

1. Go to <https://www.brevo.com> and sign up for a free account.
2. Verify your personal email address when prompted.

---

## 2. Verify your sending domain

> **Without domain verification, your emails will land in spam or be rejected outright.**
> Brevo requires SPF and DKIM at minimum; DMARC is strongly recommended.

In the Brevo dashboard:

1. Go to **Senders & IP → Domains** and click **Add a domain**.
2. Enter your domain (e.g. `example.com`).
3. Brevo will give you DNS records to add. Add all of them to your DNS provider:

| Type | Host | Value |
|------|------|-------|
| TXT | `@` or `example.com` | `v=spf1 include:spf.brevo.com ~all` |
| TXT | `brevo._domainkey` | *(DKIM public key — copy from Brevo dashboard)* |
| TXT | `@` | `v=DMARC1; p=none; rua=mailto:dmarc@example.com` |

4. Click **Verify** in the Brevo dashboard. DNS propagation can take up to 48 hours.
5. Once verified, the domain status will show a green checkmark.

The `SenderEmail` in `appsettings.json` must use this verified domain (e.g. `noreply@example.com`).

---

## 3. Get your API key

1. In the Brevo dashboard, go to **Profile → SMTP & API → API Keys**.
2. Click **Generate a new API key**, name it (e.g. `charleysnails-prod`), and copy the value.
3. **Do not commit this key to source control.** Set it using the method for your environment below.

---

## 4. Configure the API key

### Development (User Secrets)

```bash
cd Web/CharleysNails.Web
dotnet user-secrets init          # only needed once — adds a UserSecretsId to the .csproj
dotnet user-secrets set "Brevo:ApiKey" "xkeysib-..."
```

Verify it was stored:
```bash
dotnet user-secrets list
```

The `SenderEmail` and `SenderName` values in `appsettings.json` are used as-is in development.
If you want to override them locally without editing the committed file:
```bash
dotnet user-secrets set "Brevo:SenderEmail" "test@yourdomain.com"
```

### Production

Set the environment variable (double-underscore is the ASP.NET Core section separator):

```bash
# Linux / Docker
export Brevo__ApiKey="xkeysib-..."

# Windows (IIS / Service)
setx Brevo__ApiKey "xkeysib-..." /M

# Azure App Service
# Application Settings → New setting: Brevo__ApiKey = xkeysib-...
```

If `Brevo__ApiKey` is not set in production, the app will **throw at startup** and refuse to start.
This is intentional — it prevents production silently dropping confirmation emails.

The exception is demo mode (`DemoMode=true`): it never sends email, with or without a key, and stores
messages for its outbox page instead. See "Deploy the demo to Azure" in the README.

---

## 5. What happens with no key in development

If no API key is configured locally, the app starts normally with `NullEmailService`.
A warning is written to stderr at startup:

```
WARNING: Email sending disabled — no Brevo:ApiKey configured.
Run: dotnet user-secrets set "Brevo:ApiKey" "xkeysib-..."
```

Because `RequireConfirmedAccount = true` is enabled, registering without a key will leave
you on the `RegisterConfirmation` page. In development, a direct confirmation link is shown
on that page so you can still confirm accounts without receiving an email.

---

## 6. Emails sent by the app

| Trigger | Subject | Recipient |
|---------|---------|-----------|
| Registration | Confirm your email — Charley's Nails | New user |
| Forgot password | Reset your password — Charley's Nails | Account owner |
| Email change | Confirm your new email — Charley's Nails | New email address |
| Booking confirmation | *(not yet implemented)* | — |

---

## 7. Verifying delivery

Once a real API key is configured:

1. Register a new account and check the inbox for the confirmation email.
2. Check the Brevo dashboard under **Transactional → Email Log** for delivery status,
   bounces, and spam reports.
3. If emails land in spam, check domain verification and DMARC policy.
