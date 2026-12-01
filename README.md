# DaiTech Project

Monorepo containing both the **Back-End** and **Front-End** for the DaiTech e-commerce platform.

## Repository Structure

```text
Daitech-Proj/
├── Back-End/
│   └── SiteGeek/      # .NET 9 e-commerce backend (LinqToDB, FluentMigrator, MVC/Razor Admin, .NET Aspire)
└── Front-End/
    └── Daitech/       # Next.js 15 (App Router) Persian RTL storefront (Tailwind CSS v4, MUI v7)
```

## Getting Started

### Back-End (`Back-End/SiteGeek`)
- Requires **.NET 9 SDK**.
- Open `Back-End/SiteGeek/SiteGeek.sln` or run via .NET Aspire:
  ```bash
  cd Back-End/SiteGeek
  dotnet run --project src/SiteGeek.AppHost
  ```

### Front-End (`Front-End/Daitech`)
- Requires **Node.js 18+**.
- Install dependencies and run the dev server:
  ```bash
  cd Front-End/Daitech
  npm install
  npm run dev
  ```
