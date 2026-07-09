# Roman Maharjan — Portfolio Website

A personal portfolio website built with **ASP.NET Core MVC (.NET 8)** and **Entity Framework Core (SQLite)**.
Content (profile, education, experience, projects, skills, certifications, references) is stored in a
database and seeded automatically on first run from `Data/SeedData.cs`.

## Tech stack

- .NET 8 / ASP.NET Core MVC
- Entity Framework Core 8 with SQLite
- Razor views + custom CSS (light, professional theme, fully responsive)

## Project structure

```
RomanPortfolio/
├── Controllers/
│   └── HomeController.cs        # Loads data from the DB into the view model
├── Data/
│   ├── PortfolioContext.cs      # EF Core DbContext
│   └── SeedData.cs              # Seeds your CV data on first run
├── Models/                      # Profile, Education, Experience, Project, etc.
├── Views/
│   ├── Home/Index.cshtml        # Single-page portfolio
│   └── Shared/_Layout.cshtml    # Nav + footer
├── wwwroot/css/site.css         # Theme
├── Program.cs                   # App startup + DB create/seed
└── RomanPortfolio.csproj
```

## How to run

### Option A — Visual Studio
1. Open **Visual Studio 2022** (17.8+ for .NET 8).
2. `File → Open → Project/Solution` and select `RomanPortfolio.csproj`
   (or `File → Open → Folder` and pick this folder).
3. Press **F5** (or the green ▶ "https" run button).
4. The browser opens automatically at `https://localhost:7089`.

On first run the app creates `portfolio.db` and fills it with your CV data.

### Option B — Command line
```bash
dotnet restore
dotnet run
```
Then open the URL shown in the console (e.g. `https://localhost:7089`).

## Editing your content

All content lives in `Data/SeedData.cs`. To change text, add a project, etc.:
1. Edit `SeedData.cs`.
2. Delete `portfolio.db` (so it re-seeds).
3. Run again.

## Email notifications (contact form → your Gmail)

Every contact-form submission is saved to the inbox **and** emailed to you. To turn
on the email part you need a Gmail **App Password** (not your normal password):

1. Enable **2-Step Verification** on your Google account
   (https://myaccount.google.com/security).
2. Go to **App passwords** (https://myaccount.google.com/apppasswords),
   create one (name it "Portfolio"), and copy the 16-character code.
3. Paste it into `appsettings.json` → `Smtp:AppPassword` (remove the spaces).

```json
"Smtp": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "User": "roman.maharjan999@gmail.com",
  "AppPassword": "your16charapppassword",
  "FromName": "Portfolio Contact Form",
  "To": "roman.maharjan999@gmail.com"
}
```

That's it — submissions arrive in your Gmail, and hitting **Reply** replies straight
to the visitor (their address is set as Reply-To). If `AppPassword` is left blank,
email is simply skipped and messages are still stored in the inbox at `/Contact/Inbox`.

> Security tip: don't commit a real App Password to GitHub. For production use
> **User Secrets** (`dotnet user-secrets`) or environment variables instead.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (17.8+) or VS Code with the C# Dev Kit
