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

## 🚀 Quick Start (Docker, one command)

```bash
git clone https://github.com/aref-zangeneh/Ditech.git && cd Ditech
cp .env.example .env
docker compose up -d --build
```

Storefront: http://localhost:3000 · Admin: http://localhost:5002/Admin · API: http://localhost:5001/api/health

📖 **Full step-by-step guide (Persian): [GETTING_STARTED.md](GETTING_STARTED.md)**

## Getting Started (without Docker)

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
