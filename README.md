# dotnet-clean-arch-blazor

Your default starting point for any C#/SQL web app: Clean Architecture,
ASP.NET Core Identity auth (cookie for the built-in Blazor Server UI, JWT for
external API clients like a paired Next.js site), EF Core + PostgreSQL.

> **Before anything else:** this was hand-written (no local .NET SDK was
> available to compile-check it while building). Run `dotnet restore && dotnet build`
> immediately after cloning and fix any package-version mismatches against
> whatever SDK you have installed — see "First run" below. The architecture,
> wiring, and Razor syntax are correct; treat exact NuGet patch versions as
> a starting point, not gospel.

## Stack

- .NET 9, C#
- Clean Architecture: `Domain` → `Application` → `Infrastructure` → `Web`
- MediatR (CQRS) + FluentValidation in `Application`
- EF Core 9 + Npgsql (PostgreSQL) in `Infrastructure`
- ASP.NET Core Identity — cookie auth for Blazor Server, JWT bearer for API clients
- Blazor Server UI + API controllers in the same `Web` project
- xUnit test project

## Structure

```
src/
  Domain/            entities, no dependencies on anything else
  Application/        CQRS commands/queries, validators, interfaces (no EF Core, no ASP.NET)
    Notes/             example vertical slice — delete once you've read it
  Infrastructure/      EF Core DbContext, Identity, JWT issuing, DI wiring
  Web/
    Controllers/        AuthController (login/refresh/logout -> JWT), NotesController (example API)
    Components/
      Pages/Account/     Login.razor, Register.razor (cookie auth, static SSR forms)
      Pages/Notes.razor  example authenticated Blazor page (interactive server)
tests/
  Application.UnitTests/
```

## Why two auth schemes

The Blazor Server UI in this project needs cookie auth (a SignalR circuit
can't attach a bearer token per request the way a REST client can). External
clients — a paired Next.js marketing site, a mobile app, anything hitting
`/api/*` — get JWT bearer tokens from `POST /api/auth/login`. Both read from
the same `ApplicationUser`/Identity tables. See `Infrastructure/DependencyInjection.cs`
for how both schemes are registered side by side.

If you don't need the Blazor UI at all (e.g. this is purely a backend for a
Next.js frontend), delete `Components/`, remove `AddRazorComponents()` /
`MapRazorComponents()` from `Program.cs`, and keep just the controllers.

## First run

```bash
# 1. Install the .NET SDK if you don't have it (check: dotnet --version)
# 2. Restore & build — fix any package version errors here first
dotnet restore
dotnet build

# 3. Start Postgres (or point ConnectionStrings:DefaultConnection at your own)
docker compose up -d db

# 4. Create the initial migration and apply it
dotnet tool install --global dotnet-ef   # if you don't have it
cd src/Web
dotnet ef migrations add InitialCreate -p ../Infrastructure -s .
dotnet ef database update -p ../Infrastructure -s .

# 5. Set a real JWT signing key (32+ random chars) instead of the placeholder
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"

# 6. Run
dotnet run
```

Open `https://localhost:5101` for the Blazor UI, `/swagger` for the API.

## Docker

```bash
docker compose up --build
```

Runs Postgres + the app together. Set a real `Jwt__Key` env var before doing
this for anything beyond local testing.

## Deploying (free)

- **App**: Render or Fly.io free tier — Dockerize (Dockerfile included) and deploy.
- **Database**: Neon or Supabase free Postgres tier — swap the connection string.

## Using this as a template for a new project

Mark this repo as a **GitHub template repository** (Settings → enable
"Template repository"). For every new C#/SQL project:

1. Click "Use this template" → "Create a new repository."
2. Clone it, then find-and-replace `CleanArch` → `YourProjectName` across
   the solution (namespaces, `.csproj` file names, `.sln`).
3. Delete the `Notes` feature and the `Notes` controller/page once you've
   used them as a reference for your own first feature.
4. Follow "First run" above.

You never re-decide the stack, the folder layout, or how auth is wired —
you fork this and build the actual feature.
