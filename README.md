# EventMgmtRegn: Event Management & Registration Platform

Take-home assignment for Addon Shareware Private Limited.

Organizations sign up, create events, build a public landing page for each event without writing code, design a custom registration form, set ticket categories with seat limits, publish the event on a readable public link, collect free registrations (with a QR code ticket and a confirmation email) and manage everything from a dashboard. A separate admin panel lets the platform owner oversee organizations and events.

- **Live demo:** <LIVE_URL>
- **Demo video:** <VIDEO_URL>
- **Author:** Sanjeev Kumar

## Contents

1. [Tech stack and why](#tech-stack-and-why)
2. [Features completed, skipped and known issues](#features)
3. [Setup](#setup)
4. [Test credentials](#test-credentials)
5. [Database schema](#database-schema)
6. [Architecture](#architecture)
7. [Tests](#tests)
8. [Security](#security)
9. [Assumptions](#assumptions)
10. [Note on AI tools](#note-on-ai-tools)

## Tech stack and why

| Layer | Choice | Why |
|---|---|---|
| Web framework | ASP.NET Core MVC (C#, .NET <VERSION>) | Server-rendered views keep the app simple and fast; strong built-in support for authentication, anti-forgery tokens, validation and dependency injection. It is the stack I work with daily. |
| Database | **SQL Server** (LocalDB for development) | The data is strongly relational (organization → event → form fields, tickets, registrations). Seat limits need real transactions and row locking, and constraints (unique, foreign key, check) protect data integrity at the database level. |
| Data access | ADO.NET (`Microsoft.Data.SqlClient`) with **stored procedures** | SQL stays explicit and easy to reason about. One stored procedure per table with an `@Action` parameter keeps the database API small. All queries are parameterized. |
| Pattern | Repository pattern + Dependency Injection, interfaces in a separate folder | Controllers stay thin, business rules live in services, SQL lives behind repositories. Easy to read, swap and test. |
| Authentication | Cookie authentication, passwords hashed with **BCrypt**. Two separate cookie schemes: organizations and platform admin | No plain-text passwords; HttpOnly session cookies; an admin cookie cannot open organization pages and the reverse. |
| Email | **MailKit** (SMTP). Mailtrap sandbox for development | Works with any SMTP provider. If SMTP is not configured, registration still works and the email is skipped. |
| QR codes | **QRCoder** (PNG output) | Pure managed library, no `System.Drawing`, works on Windows and Linux. |
| File storage | Local storage (`wwwroot/uploads`) | Simplest option for the assignment (see known issues). |
| UI | Bootstrap 5, vanilla JavaScript | Responsive without extra build tooling. |
| Tests | xUnit | Standard .NET test framework, runs from Visual Studio's Test Explorer. |

## Features

### Completed (Core modules 1 to 9, plus the Module 10 bonus)

| Module | What works |
|---|---|
| 1. Organization auth | Sign-up (name, email, phone, password, logo, description), login, logout. Each organization sees and manages **only its own** events and registrations, enforced on the server. |
| 2. Dashboard | Total events, active events, total registrations, upcoming and past events, recent registrations, quick "create event". |
| 3. Event creation | Name, description, category, date, start/end time, venue, online or offline, organizer details, contact info, banner and logo upload. |
| 4. Landing page builder | 2 templates (Classic, Modern). Page heading, tagline, hero image. 8 section types: About, Highlights, Event Schedule, Speakers / Guests, Sponsors, Venue Details, FAQs, Contact Information. Add, remove, hide and reorder (up/down) sections, optional image per section. Primary and background colors, 6 fonts. Preview before publishing. |
| 5. Registration form builder | Full Name and Email are always collected. Quick-add presets (phone, college, course, year, company, designation, age, gender, address) or custom fields. Field types: short text, long text, email, phone, number, dropdown, radio, checkbox, date. Custom options, required or optional, min/max length and number range. The form appears automatically on the public page. |
| 6. Ticket categories and capacity | Multiple categories with quantity, event-wide maximum, registration start and end, remaining seats shown on the public page. Registration stops automatically when seats run out or the end time passes. |
| 7. Publishing and public link | Readable link `/event/{slug}`. Publish checklist, publish, unpublish, close and reopen registrations. Open to anyone without login. |
| 8. Participant registration | Server-side validation of every field, unique registration ID (`REG-XXXXXX`), chosen ticket stored. Confirmation page with a **QR code ticket** (download the QR as PNG, print or save the ticket as PDF from the browser) and a confirmation email with the QR code embedded. |
| 9. Event management dashboard | Registrations, seats remaining, registrations per ticket category, 14-day registrations chart. Participants list with search (name, email, phone, registration ID), filter by ticket and registration date, pagination, participant details, CSV export. Edit event, edit landing page, edit tickets, close registrations, publish or unpublish, cancel or delete the event. |
| 10. Admin panel (bonus) | Separate admin login at `/admin/login`. Platform dashboard (organizations, events, published, taken down, total registrations across the platform). Organizations list with search, status filter and pagination; **activate or deactivate** an organization (a deactivated organization is signed out immediately and its public events are hidden). Events list across all organizations with search and status filter; **take down** an event with a reason (the public page is switched off, the organizer sees the reason and cannot publish it again) and **restore** it. |
| 11. UI/UX | Responsive (mobile, tablet, desktop). Client and server validation. Empty states, error messages, loading state on sign-up and event forms. |

Bonus items done: admin panel, QR ticket, two landing page templates, registrations-over-time chart, custom validation rules (min/max length, number range), automated tests.

### Skipped

- Drag-and-drop section ordering (up/down buttons are used)
- File-upload form field
- Multiple event images and promotional video link

### Known issues and limitations

- Uploaded images are stored on local disk. On hosts with an ephemeral disk they can disappear after a redeploy. For production, move storage to Cloudinary or S3 behind `IFileStorageService`.
- The confirmation email is sent inside the request (10 second timeout). A production version should use a background queue with retries.
- Registration windows use IST (see assumptions), but the dashboard's "active, upcoming and past" split uses the SQL Server clock date. On a server in another timezone the day boundary can differ by a few hours.
- No CAPTCHA or rate limiting on the public registration form, and no lockout after repeated failed logins (organization or admin).
- No password reset or email verification for organizations.
- The QR code contains the link of the ticket page. There is no scanner or check-in screen; an organizer can look a registration up by its ID under Participants.
- Visitors cannot report an event. The admin takes events down on their own judgement.
- Deactivated organizations are checked on every request with a 30-second cache. It is immediate on a single server; with several servers it can take up to 30 seconds.
- Only the registration form uses the strict email check. Organization sign-up and the event contact email use the framework's lenient email validation.
- Cancelling an event is permanent and does not email participants.
- Links in confirmation emails and QR codes use the request's host name. In production a fixed base URL should be configured.
- CSV export is capped at 50,000 rows.

## Setup

### Prerequisites

- Visual Studio 2022 or later (ASP.NET workload) or the .NET SDK
- SQL Server LocalDB (installed with Visual Studio) or any SQL Server instance
- SSMS or the SQL Server Object Explorer in Visual Studio (to run the script)

### Steps

1. **Clone** the repository and open `EventMgmtRegn.sln`.
2. **Create the database.** Create an empty database named `EventMgmtRegnDb`, then run `Database/schema.sql` on it. The script creates all tables, the `vw_Events` view and the stored procedures.
3. **Configure settings.** Check the connection string in `appsettings.json`. Copy values from `appsettings.Example.json` if needed. If your SQL Server instance is not `(localdb)\MSSQLLocalDB`, change `Server=` (or override it in User Secrets).
4. **Add secrets.** Secrets are never committed. In Visual Studio right-click the project and choose **Manage User Secrets**, then add:

   ```json
   {
     "Admin": {
       "Email": "admin@example.com",
       "Password": "choose-a-password-of-8-or-more-characters"
     },
     "Email": {
       "Host": "sandbox.smtp.mailtrap.io",
       "Port": 2525,
       "UserName": "YOUR_MAILTRAP_USERNAME",
       "Password": "YOUR_MAILTRAP_PASSWORD"
     }
   }
   ```

   - `Admin` creates the platform admin account on first start, only if no admin exists yet (no sign-up page for admins).
   - `Email` is optional. Without it everything works except the confirmation email.
5. **Run** with F5 (or `dotnet run`) and open the URL shown in the console.
6. **(Optional) Run the tests:** Test → Run All Tests.

When hosting, the same settings can be given as environment variables, for example `ConnectionStrings__DefaultConnection`, `Admin__Email`, `Admin__Password` and `Email__Host`.

Uploaded files go to `wwwroot/uploads/` (created automatically, not committed).

### Quick tour

1. `/Account/Register` and create an organization.
2. Create an event, then use its page to build the landing page, form and tickets.
3. Publish it from the **Publish** page, open the public link in a private window and register. The confirmation page shows the QR ticket.
4. Check **Participants** and export the CSV.
5. Open `/admin/login`, sign in as admin, and try deactivating an organization or taking down an event.

## Test credentials

| Where | Email | Password |
|---|---|---|
| Live demo organization | <DEMO_EMAIL> | <DEMO_PASSWORD> |
| Live demo admin (`/admin/login`) | <ADMIN_EMAIL> | <ADMIN_PASSWORD> |
| Local setup, organization | Register a new organization at `/Account/Register` | |
| Local setup, admin | The email and password you put under `Admin` in User Secrets | |

## Database schema

```mermaid
erDiagram
    Organizations ||--o{ Events : owns
    Events ||--o| LandingPages : has
    Events ||--o{ PageSections : has
    Events ||--o{ FormFields : defines
    Events ||--o{ TicketCategories : offers
    Events ||--o{ Registrations : receives
    TicketCategories ||--o{ Registrations : chosen_in
    Registrations ||--o{ RegistrationAnswers : has
    FormFields |o--o{ RegistrationAnswers : answered_by

    Organizations {
        int Id PK
        string Email UK
        string PasswordHash
        string Role
        bool IsActive
    }
    Events {
        int Id PK
        int OrganizationId FK
        string Slug UK
        string Status
        string TakedownReason
        bool RegistrationClosed
        datetime RegStartAt
        datetime RegEndAt
        int MaxRegistrations
        bool IsDeleted
    }
    LandingPages {
        int EventId PK
        string Template
        string PrimaryColor
        string FontFamily
    }
    PageSections {
        int Id PK
        int EventId FK
        string SectionType
        string ItemsJson
        int SortOrder
        bool IsVisible
    }
    FormFields {
        int Id PK
        int EventId FK
        string SystemKey
        string FieldType
        bool IsRequired
        string OptionsJson
    }
    TicketCategories {
        int Id PK
        int EventId FK
        string Name
        int Quantity
    }
    Registrations {
        int Id PK
        int EventId FK
        int TicketCategoryId FK
        string RegistrationCode UK
        string FullName
        string Email
    }
    RegistrationAnswers {
        int Id PK
        int RegistrationId FK
        int FormFieldId FK
        string FieldLabel
        string Value
    }
```

### Tables

| Table | Purpose and notable design |
|---|---|
| `Organizations` | Accounts. Unique email, BCrypt hash, `Role` (Org or Admin) and `IsActive`. The admin account is a row with `Role = 'Admin'`, created from configuration on first start. |
| `Events` | One row per event. `Slug` is unique (used in the public link). `Status` is Draft, Published, Unpublished, Cancelled or TakenDown (CHECK constraint). `TakedownReason` is filled when the admin takes an event down. Soft delete with `IsDeleted`. |
| `LandingPages` | One row per event: template, heading, colors, font, hero image. |
| `PageSections` | Landing page sections in order (`SortOrder`). Lists such as speakers or FAQs are stored as JSON in `ItemsJson`, so a new section type needs no new table. |
| `FormFields` | The registration form of an event. `SystemKey` marks Full Name, Email and Phone (a filtered unique index allows each once per event). Options and rules are stored with the field. |
| `TicketCategories` | Ticket types with a quantity. Unique name per event. |
| `Registrations` | One row per registration. Unique `RegistrationCode` and unique (`EventId`, `Email`). Full Name, Email and Phone are real columns so search and export are fast. |
| `RegistrationAnswers` | All other form answers. `FieldLabel` is a snapshot, so changing or deleting a field later does not corrupt old registrations (`FormFieldId` becomes NULL if the field is deleted). |

The view `vw_Events` joins events with their organization and the registration count. It also exposes `TakedownReason` and `OrganizationIsActive`, which the public page uses to hide events of deactivated organizations.

### Stored procedures (one per table, selected by `@Action`)

| Procedure | Actions |
|---|---|
| `sp_Organization` | REGISTER, EMAIL_EXISTS, GET_BY_EMAIL, GET_BY_ID |
| `sp_Event` | CREATE, UPDATE, UPDATE_REG_SETTINGS, SET_STATUS, SET_REGISTRATION_CLOSED, DELETE, GET_BY_ID, GET_PUBLIC_BY_SLUG, GET_BY_ORG, GET_UPCOMING, GET_PAST, SLUG_EXISTS, DASHBOARD_STATS |
| `sp_LandingPage` | GET, SAVE |
| `sp_PageSection` | GET_BY_EVENT, GET_BY_ID, ADD, UPDATE, DELETE, TOGGLE_VISIBLE, MOVE_UP, MOVE_DOWN |
| `sp_FormField` | GET_BY_EVENT, SEED_DEFAULTS, ADD, UPDATE, DELETE, MOVE_UP, MOVE_DOWN |
| `sp_TicketCategory` | GET_BY_EVENT, ADD, UPDATE, DELETE |
| `sp_Registration` | CREATE, GET_BY_CODE, GET_RECENT_BY_ORG, SEARCH_COUNT, SEARCH, GET_DETAIL, GET_ANSWERS, GET_ANSWERS_BY_EVENT, DAILY_COUNTS |
| `sp_Admin` | GET_ADMIN_BY_EMAIL, SEED_ADMIN, PLATFORM_STATS, ORG_COUNT, ORG_SEARCH, ORG_SET_ACTIVE, EVENT_COUNT, EVENT_SEARCH, EVENT_GET, EVENT_TAKEDOWN, EVENT_RESTORE |

`sp_Admin` is the one procedure that is not tied to a single table: it holds the platform-wide queries of the admin panel. Keeping them apart means the organization-scoped procedures always filter by `OrganizationId` and can never lose that filter by accident.

## Architecture

```
Request -> Controller -> Service -> Repository -> IDbHelper (ADO.NET) -> stored procedure
```

```
EventMgmtRegn/
  Controllers/    thin: bind input, call a service, return a view or redirect
  Services/       business rules (RegistrationRules, FormSubmissionValidator, publishing checks, CSV, QR, admin)
  Interfaces/     contracts for services, repositories, db helper, email, QR, file storage
  Repositories/   one class per table, maps stored procedure results to models
  Data/           DbHelper (connection, parameters, readers)
  Extensions/     AppClock (IST), claims helper, color helper, session validator, admin auth scheme
  Models/         Entities, ViewModels, options
  Views/          Razor views and partials (_EventLanding is shared by preview and public page)
  Database/       schema.sql (tables, view, stored procedures)
  wwwroot/        css, js, uploads (git-ignored)
EventMgmtRegn.Tests/   xUnit tests
```

Everything is wired through Dependency Injection in `Program.cs`.

### Key decisions

- **Seat safety.** The registration stored procedure runs in a transaction and locks the event row (`UPDLOCK, HOLDLOCK`). Window, closed flag, event capacity, ticket capacity and duplicate email are checked inside that transaction, so two people cannot take the last seat. The service checks the same rules first only to give friendly messages.
- **One rule set.** `RegistrationRules` decides whether registration is open and how many seats are left. The management dashboard, the publish page, the public page and the registration service all use it, and it is covered by unit tests.
- **Validation in layers.** Browser attributes for instant feedback, server validation (`FormSubmissionValidator` and view-model attributes) as the real check, and database constraints as the last safety net.
- **Preview equals live.** The landing page preview and the public page render the same partial.
- **Separate admin login.** The admin has its own cookie scheme, login page (`/admin/login`) and role check. Admin accounts are created from configuration, never through a sign-up form, and cannot sign in through the organization login.
- **Moderation reuses the status.** Taking an event down is a status (`TakenDown`), so the existing rules (only Published events are public, only Draft or Unpublished events can be published) apply automatically.
- **Deactivation takes effect at once.** A cookie validation hook checks on every request that the organization is still active (30-second cache, cleared when the admin deactivates), so an old login cookie stops working.
- **QR ticket.** The QR contains the ticket page link. The PNG is generated on demand and embedded in the confirmation email as an inline image, because many email clients block remote images.

## Tests

The `EventMgmtRegn.Tests` project has 35 xUnit tests. Run them with **Test → Run All Tests**.

- `RegistrationRulesTests`: open, not started, ended, event over, cancelled, closed by the organizer, not configured, sold out (event maximum and ticket category), seats per category and total capacity.
- `FormSubmissionValidatorTests`: required and optional fields, email and phone formats, number range, minimum length, dropdown and checkbox options, and how answers are split between the registration columns and the answers table.
- `HelperTests`: color validation, readable text color, option parsing and `LIKE` escaping.

Writing these tests exposed a real weakness: .NET's `EmailAddressAttribute` accepts addresses without a domain extension (`user@domain`). The registration form now uses a stricter check.

## Security

- Passwords hashed with BCrypt. Login errors are generic (no hint whether the email exists). The admin login also runs a dummy BCrypt check for unknown emails so response time does not reveal them.
- Server-side access control: the organization id comes from the signed-in user's claims, never from the request. Every event-related query is scoped by organization in the service **and** in SQL. Other organizations' resources return 404.
- Admin pages accept only the admin cookie with the Admin role; organization pages ignore it.
- Anti-forgery tokens on every POST (global filter). HttpOnly auth cookies.
- All SQL goes through parameterized stored procedures (no SQL injection). Search text is also escaped for `LIKE` wildcards.
- Output is HTML-encoded by Razor; user text in emails is encoded too.
- Uploads: extension and size checks, random file names.
- Landing page colors and fonts are validated against a whitelist before being used in inline CSS.
- CSV export neutralizes spreadsheet formula injection.
- The QR image and the ticket page are served only for a valid slug and registration ID pair.
- Secrets (database, email, admin password) live in User Secrets or environment variables, never in the repository.

## Assumptions

- All registrations are free. One registration per email per event.
- Registration start/end times and the displayed registration times are in **IST (UTC+5:30)**.
- Phone numbers are 10-digit Indian mobile numbers (start with 6 to 9).
- Full Name and Email are always collected. Phone is optional to remove.
- A published event is public only while its status is Published and its organization is active. Unpublished, cancelled, taken-down or deleted events show a "not available" page.
- An event's slug does not change when the event is renamed, so shared links keep working.
- An event that is already over cannot be published. Registration must close before the event ends.
- An event can have up to 10 ticket categories and a form up to 30 fields.
- Deleting an event is a soft delete.
- The platform admin is created from the `Admin` settings on first start. A takedown needs a reason of at least 10 characters. A restored event returns to Unpublished and the organizer publishes it again.
- Reporting is out of band: the admin can take down any event without a user report.

## Note on AI tools

AI coding tools were used as allowed by the assignment. I reviewed the code, tested every module and can explain and change any part of it.