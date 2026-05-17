# Birthday Wisher 🎂

A production-ready **.NET 8 console application** that automatically sends personalized
birthday wishes to employees via **Gmail SMTP**. Scheduled entirely for free using
**GitHub Actions** — no server, no database, no monthly bill.

---

## How It Works

```
GitHub Actions cron (03:30 UTC = 09:00 AM IST)
        │
        ▼
  dotnet run
        │
        ├── reads  data/employees.json
        ├── finds  today's birthdays
        ├── renders BirthdayEmail.html (Scriban template)
        └── sends  email via Gmail SMTP
                   To:  birthday person
                   CC:  all teammates
```

---

## Project Structure

```
BirthdayWisher/
├── .github/
│   └── workflows/
│       └── birthday-wisher.yml   ← GitHub Actions schedule
├── src/
│   ├── BirthdayWisher.csproj
│   ├── Program.cs
│   ├── Models/
│   │   ├── Employee.cs           ← data model + HasBirthdayToday
│   │   └── AppSettings.cs        ← EmailSettings nested class
│   ├── Services/
│   │   ├── IEmployeeService.cs
│   │   ├── EmployeeService.cs    ← reads JSON, custom DateOnly converter
│   │   ├── IEmailService.cs
│   │   └── EmailService.cs       ← MailKit + Scriban rendering
│   └── Templates/
│       └── BirthdayEmail.html    ← responsive HTML email (inline CSS)
└── data/
    └── employees.json            ← ✏️  edit this to add your team
```

---

## Setup Guide

### 1 — Clone the repo

```bash
git clone https://github.com/YOUR_USERNAME/birthday-wisher.git
cd birthday-wisher
```

### 2 — Add your employees

Edit **`data/employees.json`**. Each record needs:

```json
{
  "Id": 5,
  "Name": "Jane Doe",
  "Email": "jane.doe@yourcompany.com",
  "DateOfBirth": "1995-06-15",
  "Department": "Engineering",
  "TeamName": "Alpha Team",
  "Role": "Senior Engineer"
}
```

> Employees on the same **TeamName** are CC'd on each other's birthday emails.

### 3 — Create a Gmail App Password

> You need a Google account with **2-Step Verification** enabled.

1. Go to [myaccount.google.com/security](https://myaccount.google.com/security)
2. Click **2-Step Verification → App passwords** (scroll to the bottom)
3. Select **Mail** + **Other** → name it `Birthday Wisher`
4. Copy the 16-character password (e.g. `abcd efgh ijkl mnop`)

### 4 — Add GitHub Secrets

In your repo: **Settings → Secrets and variables → Actions → New repository secret**

| Secret name          | Value                                      |
|----------------------|--------------------------------------------|
| `SENDER_EMAIL`       | Your Gmail address (e.g. `you@gmail.com`)  |
| `SENDER_NAME`        | Display name (e.g. `HR Team`)              |
| `GMAIL_APP_PASSWORD` | The 16-char App Password from step 3       |

### 5 — Push and do a manual test run

```bash
git add data/employees.json
git commit -m "Add team employees"
git push origin main
```

Then in the GitHub UI:

1. Go to **Actions → Birthday Wisher**
2. Click **Run workflow → Run workflow**
3. Watch the logs — look for `✅ Email sent` or `❌` error messages

---

## Cron Schedule Explained

```
30 3 * * *
│  │
│  └──── 3 AM UTC  →  8:30 AM UTC+5:30 (IST)... wait, 3:30 UTC = 9:00 AM IST
└─────── minute 30
```

GitHub Actions runs on **UTC**. India Standard Time is **UTC +5:30**, so:

- `03:30 UTC` = **09:00 AM IST** ✅

To change the time, update the `cron:` line in `.github/workflows/birthday-wisher.yml`.

---

## Running Locally

```bash
cd src

# Set env vars (PowerShell)
$env:SENDER_EMAIL      = "you@gmail.com"
$env:SENDER_NAME       = "HR Team"
$env:GMAIL_APP_PASSWORD = "abcdefghijklmnop"
$env:GITHUB_WORKSPACE  = (Get-Item ..).FullName

dotnet run
```

---

## Console Output Reference

| Symbol | Meaning                              |
|--------|--------------------------------------|
| 🎂     | Birthday person found / being processed |
| ✅     | Email sent successfully              |
| ❌     | Email failed (other birthdays continue) |
| 🎈     | No birthdays today                   |

---

## Future Upgrade Path

| Current                  | Upgrade path                                          |
|--------------------------|-------------------------------------------------------|
| `data/employees.json`    | PostgreSQL or Azure SQL via Entity Framework Core     |
| GitHub Actions scheduler | Azure Functions timer trigger or AWS Lambda + EventBridge |
| Gmail SMTP               | SendGrid / AWS SES (higher volume, better analytics)  |
| Single repo              | Multi-tenant: per-org JSON or DB table                |

---

## Tech Stack

- **.NET 8** — console app, `DateOnly`, top-level statements
- **MailKit 4.8** — RFC-compliant SMTP with STARTTLS
- **Scriban 5.12** — fast, safe HTML template engine
- **GitHub Actions** — free CI/CD for scheduling
- **Gmail SMTP** — free for personal/small-team use
