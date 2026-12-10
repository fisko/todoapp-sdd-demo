# Implementation Plan: Autentikimi i përdoruesve

**Branch**: `001-user-auth` | **Date**: 2026-12-10 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-user-auth/spec.md`

## Summary

Shtohet autentikim me ASP.NET Core Identity (cookie) mbi SQLite ekzistues. Dy role: `Admin` dhe `User`. `TodoItem` merr një pronar opsional. Lista është publike; krijimi/ndryshimi/fshirja kërkojnë hyrje, me kontroll pronësie në server. Administratori fillestar krijohet nga konfigurimi (user-secrets / App Settings), kurrë nga kodi. Logjika e autorizimit ndahet në një klasë të pastër që testohet me xUnit.

## Technical Context

**Language/Version**: C# / .NET 10 (nullable enabled)

**Primary Dependencies**: ASP.NET Core MVC, EF Core SQLite (ekzistues); shtohet `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.*

**Storage**: SQLite `todo.db` (e njëjta bazë), krijuar me `EnsureCreated`

**Testing**: xUnit (projekt i ri `tests/TodoApp.Tests`), SQLite in-memory kur duhet DB

**Target Platform**: Web (lokalisht dhe Azure App Service)

**Project Type**: web-application (MVC me Views)

**Performance Goals**: Standardet e një aplikacioni të vogël; pa objektiva të veçantë

**Constraints**: Pa sekrete në kod/repo; validim në server; UI në shqip

**Scale/Scope**: Përdorues të pakët; 3 pamje të reja (Regjistrim, Hyrje, Konfirmim fshirjeje)

## Constitution Check

| Parimi | Status | Si plotësohet |
|--------|--------|---------------|
| I. Kod i qartë, komente shqip | Kalon | Klasa të vogla, komente të shkurtra në shqip |
| II. Teste për çdo funksion të ri | Kalon | xUnit për autorizim, seeder, pronësi te Create |
| III. Pa sekrete | Kalon | Fjalëkalimi i adminit vetëm nga user-secrets/App Settings; asnjë vlerë në `appsettings*.json` |
| IV. Validim në server | Kalon | DataAnnotations + `ModelState`, `ValidateAntiForgeryToken`, `[Bind]` |
| V. Degë + PR | Kalon | Puna në degë, jo `main` |
| Kufizime teknike | Kalon me shënim | Paketë e re e justifikuar te research.md (Identity është i domosdoshëm për kërkesën) |

Pas dizajnit: pa shkelje.

## Project Structure

### Documentation (this feature)

```text
specs/001-user-auth/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── routes.md
└── tasks.md             # krijohet nga /speckit-tasks
```

### Source Code (repository root)

```text
Controllers/
├── AccountController.cs     # i ri: Register, Login, Logout, AccessDenied
└── TodosController.cs       # ndryshohet: [Authorize], pronësi, Delete me konfirmim
Data/
├── AppDbContext.cs          # ndryshohet: IdentityDbContext<ApplicationUser>
└── AdminSeeder.cs           # i ri: rolet + admini fillestar nga konfigurimi
Models/
├── ApplicationUser.cs       # i ri
├── TodoItem.cs              # ndryshohet: OwnerId, Owner
└── AccountViewModels.cs     # i ri: Register/Login
Services/
├── TodoAuthorization.cs     # i ri: logjika e pastër CanModify
└── AlbanianIdentityErrorDescriber.cs  # i ri: mesazhet e Identity në shqip
Views/
├── Account/Register.cshtml, Login.cshtml, AccessDenied.cshtml   # të reja
├── Todos/Index.cshtml, Delete.cshtml       # Index ndryshohet, Delete i ri
└── Shared/_Layout.cshtml                    # ndryshohet: Hyr/Regjistrohu/Dil
Program.cs                    # ndryshohet: Identity, cookie, seeder
TodoApp.csproj                # ndryshohet: paketa + përjashtim i tests\**
tests/TodoApp.Tests/          # projekt xUnit i ri
```

**Structure Decision**: Mbahet projekti MVC ekzistues me strukturën e tij; shtohen vetëm skedarët e nevojshëm dhe një projekt testesh i veçantë. `TodoApp.csproj` duhet të përjashtojë `tests\**` nga kompilimi. Baza e re krijohet me `EnsureCreated`; `todo.db` e vjetër fshihet, ndaj FR-013 vlen për bazë të re.

## Complexity Tracking

Nuk ka shkelje të konstitucionit për t'u justifikuar.
