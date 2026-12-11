# EventMgmtRegn: Event Management & Registration Platform

Take-home assignment for Addon Shareware Private Limited.

Organizations sign up, create events, build a public landing page for each event without writing code, design a custom registration form, set ticket categories with seat limits, publish the event on a readable public link, collect free registrations and manage everything from a dashboard.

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
7. [Security](#security)
8. [Assumptions](#assumptions)
9. [Note on AI tools](#note-on-ai-tools)

## Tech stack and why

| Layer | Choice | Why |
|---|---|---|
| Web framework | ASP.NET Core MVC (C#, .NET <VERSION>) | Server-rendered views keep the app simple and fast; strong built-in support for authentication, anti-forgery tokens, validation and dependency injection. It is the stack I work with daily. |
| Database | **SQL Server** (LocalDB for development) | The data is strongly relational (organization → event → form fields, tickets, registrations). Seat limits need real transactions and row locking, and constraints (unique, foreign key, check) protect data integrity at the database level. |
| Data access | ADO.NET (`Microsoft.Data.SqlClient`) with **stored procedures** | SQL stays explicit and easy to reason about. One stored procedure per table with an `@Action` parameter keeps the database API small. All queries are parameterized. |
| Pattern | Repository pattern + Dependency Injection, interfaces in a separate folder | Controllers stay thin, business rules live in services, SQL lives behind repositories. Easy to read and to swap or test. |
| Authentication | Cookie authentication, passwords hashed with **BCrypt** | No plain-text passwords; HttpOnly session cookie. |
| Email | **MailKit** (SMTP). Mailtrap sandbox for development | Works with any SMTP provider. If SMTP is not configured, registration still works and the email is skipped. |
| File storage | Local storage (`wwwroot/uploads`) | Simplest option for the assignment (see known issues). |
| UI | Bootstrap 5, vanilla JavaScript | Responsive without extra build tooling. |

## Features

### Completed (Core modules 1 to 9)

| Module | What works |
|---|---|
| 1. Organization auth | Sign-up (name, email, phone, password, logo, description), login, logout. Each organization sees and manages **only its own** events and registrations, enforced on the server. |
| 2. Dashboard | Total events, active events, total registrations, upcoming and past events, recent registrations, quick "create event". |
| 3. Event creation | Name, description, category, date, start/end time, venue, online or offline, organizer details, contact info, banner and logo upload. |
| 4. Landing page builder | 2 templates (Classic, Modern). Page heading, tagline, hero image. 8 section types: About, Highlights, Event Schedule, Speakers / Guests, Sponsors, Venue Details, FAQs, Contact Information. Add, remove, hide and reorder (up/down) sections, optional image per section. Primary and background colors, 6 fonts. Preview before publishing. |
| 5. Registration form builder | Full Name and Email are always collected. Quick-add presets (phone, college, course, year, company, designation, age, gender, address) or custom fields. Field types: short text, long text, email, phone, number, dropdown, radio, checkbox, date. Custom options, required or optional, min/max length and number range. The form appears automatically on the public page. |
| 6. Ticket categories and capacity | Multiple categories with quantity, event-wide maximum, registration start and end, remaining seats shown on the public page. Registration stops automatically when seats run out or the end time passes. |
| 7. Publishing and public link | Readable link `/event/{slug}`. Publish checklist, publish, unpublish, close and reopen registrations. Open to anyone without login. |
| 8. Participant registration | Server-side validation of every field, unique registration ID (`REG-XXXXXX`), chosen ticket stored, confirmation page (print or save as PDF from the browser), confirmation email. |
| 9. Event management dashboard | Registrations, seats remaining, registrations per ticket category, 14-day registrations chart. Participants list with search (name, email, phone, registration ID), filter by ticket and registration date, pagination, participant details, CSV export. Edit event, edit landing page, edit tickets, close registrations, publish or unpublish, cancel or delete the event. |
| 11. UI/UX | Responsive (mobile, tablet, desktop). Client and server validation. Empty states, error messages, loading state on sign-up and event forms. |

Bonus items done: two landing page templates, registrations-over-time chart, custom validation rules (min/max length, number range).

### Skipped

- Admin panel (Module 10, bonus)
- Downloadable ticket with QR code (bonus). The confirmation page can be printed or saved as PDF.
- Drag-and-drop section ordering (up/down buttons are used)
- File-upload form field, multiple event images, promotional video link
- Automated tests

### Known issues and limitations

- Uploaded images are stored on local disk. On hosts with an ephemeral disk they can disappear after a redeploy. For production, move storage to Cloudinary or S3 behind `IFileStorageService`.
- The confirmation email is sent inside the request (10 second timeout). A production version should use a background queue with retries.
- Registration windows use IST (see assumptions), but the dashboard's "active, upcoming and past" split uses the SQL Server clock date. On a server in another timezone the day boundary can differ by a few hours.
- No CAPTCHA or rate limiting on the public registration form.
- No password reset or email verification for organizations.
- Cancelling an event is permanent and does not email participants.
- Links in confirmation emails use the request's host name. In production a fixed base URL should be configured.
- CSV export is capped at 50,000 rows.

## Setup

### Prerequisites

- Visual Studio 2022 or later (ASP.NET workload) or the .NET SDK
- SQL Server LocalDB (installed with Visual Studio) or any SQL Server instance
- SSMS or the SQL Server Object Explorer in Visual Studio (to run the script)

### Steps

1. **Clone** the repository and open `EventMgmtRegn.sln`.
2. **Create the database.** Create an empty database named `EventMgmtRegnDb`, then run `Database/schema.sql` on it. The script creates all tables, the `vw_Events` view and the stored procedures.
3. **Configure settings.** Check the connection string in `appsettings.json`. Copy values from `appsettings.Example.json` if needed. If your SQL Server instance is not `(localdb)\MSSQLLocalDB`, change `Server=`.
4. **(Optional) Configure email.** Secrets are never committed. In Visual Studio right-click the project and choose **Manage User Secrets**, then add:

   ```json
   {
     "Email": {
       "Host": "sandbox.smtp.mailtrap.io",
       "Port": 2525,
       "UserName": "YOUR_MAILTRAP_USERNAME",
       "Password": "YOUR_MAILTRAP_PASSWORD"
     }
   }
   ```

   Without this, everything works except the confirmation email.
5. **Run** with F5 (or `dotnet run`) and open the URL shown in the console.

Uploaded files go to `wwwroot/uploads/` (created automatically, not committed).

### Quick tour

1. `/Account/Register` and create an organization.
2. Create an event, then use its page to build the landing page, form and tickets.
3. Publish it from the **Publish** page, open the public link in a private window and register.
4. Check **Participants** and export the CSV.

## Test credentials

| Where | Email | Password |
|---|---|---|
| Live demo organization | <DEMO_EMAIL> | <DEMO_PASSWORD> |
| Local setup | Register a new organization at `/Account/Register` | |

No admin account exists because the admin panel was not built.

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
| `Organizations` | Accounts. Unique email, BCrypt hash, `Role` (Org or Admin) and `IsActive` are ready for a future admin panel. |
| `Events` | One row per event. `Slug` is unique (used in the public link). `Status` is Draft, Published, Unpublished or Cancelled (CHECK constraint). Soft delete with `IsDeleted`. |
| `LandingPages` | One row per event: template, heading, colors, font, hero image. |
| `PageSections` | Landing page sections in order (`SortOrder`). Lists such as speakers or FAQs are stored as JSON in `ItemsJson`, so a new section type needs no new table. |
| `FormFields` | The registration form of an event. `SystemKey` marks Full Name, Email and Phone (a filtered unique index allows each once per event). Options and rules are stored with the field. |
| `TicketCategories` | Ticket types with a quantity. Unique name per event. |
| `Registrations` | One row per registration. Unique `RegistrationCode` and unique (`EventId`, `Email`). Full Name, Email and Phone are real columns so search and export are fast. |
| `RegistrationAnswers` | All other form answers. `FieldLabel` is a snapshot, so changing or deleting a field later does not corrupt old registrations (`FormFieldId` becomes NULL if the field is deleted). |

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

## Architecture

```
Request -> Controller -> Service -> Repository -> IDbHelper (ADO.NET) -> stored procedure
```

```
EventMgmtRegn/
  Controllers/    thin: bind input, call a service, return a view or redirect
  Services/       business rules (RegistrationRules, FormSubmissionValidator, publishing checks, CSV)
  Interfaces/     contracts for services, repositories, db helper, email, file storage
  Repositories/   one class per table, maps stored procedure results to models
  Data/           DbHelper (connection, parameters, readers)
  Models/         Entities, ViewModels, options
  Views/          Razor views and partials (_EventLanding is shared by preview and public page)
  Database/       schema.sql (tables, view, stored procedures)
  wwwroot/        css, js, uploads (git-ignored)
```

Everything is wired through Dependency Injection in `Program.cs`.

### Key decisions

- **Seat safety.** The registration stored procedure runs in a transaction and locks the event row (`UPDLOCK, HOLDLOCK`). Window, closed flag, event capacity, ticket capacity and duplicate email are checked inside that transaction, so two people cannot take the last seat. The service checks the same rules first only to give friendly messages.
- **One rule set.** `RegistrationRules` decides whether registration is open and how many seats are left. The management dashboard, the publish page, the public page and the registration service all use it.
- **Validation in layers.** Browser attributes for instant feedback, server validation (`FormSubmissionValidator` and view-model attributes) as the real check, and database constraints as the last safety net.
- **Preview equals live.** The landing page preview and the public page render the same partial.

## Security

- Passwords hashed with BCrypt. Login errors are generic (no hint whether the email exists).
- Server-side access control: the organization id comes from the signed-in user's claims, never from the request. Every event-related query is scoped by organization in the service **and** in SQL. Other organizations' resources return 404.
- Anti-forgery tokens on every POST (global filter). HttpOnly auth cookie.
- All SQL goes through parameterized stored procedures (no SQL injection). Search text is also escaped for `LIKE` wildcards.
- Output is HTML-encoded by Razor; user text in emails is encoded too.
- Uploads: extension and size checks, random file names.
- Landing page colors and fonts are validated against a whitelist before being used in inline CSS.
- CSV export neutralizes spreadsheet formula injection.
- Secrets live in User Secrets or environment variables, never in the repository.

## Assumptions

- All registrations are free. One registration per email per event.
- Registration start/end times and the displayed registration times are in **IST (UTC+5:30)**.
- Phone numbers are 10-digit Indian mobile numbers (start with 6 to 9).
- Full Name and Email are always collected. Phone is optional to remove.
- A published event is public only while its status is Published. Unpublished, cancelled or deleted events show a "not available" page.
- An event's slug does not change when the event is renamed, so shared links keep working.
- An event that is already over cannot be published. Registration must close before the event ends.
- An event can have up to 10 ticket categories and a form up to 30 fields.
- Deleting an event is a soft delete.

## Note on AI tools

AI coding tools were used as allowed by the assignment. I reviewed the code, tested every module and can explain and change any part of it.