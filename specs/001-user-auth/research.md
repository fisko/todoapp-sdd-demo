# Research: Autentikimi i përdoruesve

## 1. Identity + cookie
- **Decision**: ASP.NET Core Identity me `AddIdentity<ApplicationUser, IdentityRole>` dhe cookie të paracaktuara; `IdentityDbContext` në të njëjtin `AppDbContext`.
- **Rationale**: Jep hash fjalëkalimesh, lockout, rolet dhe cookie pa kod të vetë (FR-010). Kërkuar nga përdoruesi.
- **Alternatives**: Autentikim i vetë-shkruar (rrezik sigurie); JWT (e panevojshme për MVC me Views).
- **Paketa e re**: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.* — e domosdoshme, sepse `AddIdentity` për EF nuk vjen me framework-un; përputhet me EF Core 10 ekzistues.

## 2. Rregullat nga spec-u
- Fjalëkalimi: `RequiredLength = 8`, pa kërkesa shtesë (shkronjë/shifër/simbol çaktivizohen).
- Lockout: `MaxFailedAccessAttempts = 5`, `DefaultLockoutTimeSpan = 5 min`; `lockoutOnFailure: true` te `PasswordSignInAsync`.
- Seanca: `ExpireTimeSpan = 8h`, `SlidingExpiration = true`. Cookie `HttpOnly`, `SecurePolicy = SameAsRequest` (lokalisht funksionon edhe mbi http; në prodhim `UseHttpsRedirection`/HSTS e detyrojnë https). `AccessDeniedPath = /Account/AccessDenied` (faqe në shqip me status 403).
- Mesazhet e Identity (email i dyfishtë, fjalëkalim i shkurtër, lockout, hyrje e gabuar) vijnë në shqip përmes një `IdentityErrorDescriber` të personalizuar.
- Email unik: `User.RequireUniqueEmail = true`.
- Mesazh i përgjithshëm për hyrje të gabuar (nuk zbulon cila fushë).

## 3. Administratori fillestar
- **Decision**: `AdminSeeder` lexon `InitialAdmin:Email` dhe `InitialAdmin:Password` nga konfigurimi. Lokalisht me `dotnet user-secrets`; në Azure App Settings (`InitialAdmin__Email`, `InitialAdmin__Password`). Nëse mungojnë, regjistrohet paralajmërim dhe nuk krijohet admin. Krijon rolet `Admin` dhe `User` nëse mungojnë; nuk ndryshon adminin ekzistues.
- **Rationale**: Plotëson FR-009 dhe konstitucionin III. Nuk shtohet asgjë te `appsettings*.json`.
- Nëse përdoruesi me email-in e adminit ekziston tashmë si përdorues i zakonshëm, seeder-i NUK e ngre në `Admin` dhe nuk ndryshon fjalëkalimin; regjistron paralajmërim. Arsyeja: ngritja automatike do t'i jepte admin kujtdo që ka regjistruar paraprakisht atë email.

## 4. Autorizimi
- **Decision**: `TodoAuthorization.CanModify(ownerId, userId, isAdmin)` — e vërtetë nëse `isAdmin`, ose nëse `ownerId` nuk është bosh dhe barabartë me `userId`. Controller-i e thërret para Edit/Delete dhe kthen `Forbid()` përndryshe. Pamjet e përdorin të njëjtën logjikë për të shfaqur butonat.
- **Rationale**: Logjikë e pastër, e testueshme pa HTTP (FR-006/007/008/013).
- `[Authorize]` në klasë, `[AllowAnonymous]` vetëm te `Index`. `Toggle` trajtohet si ndryshim: kërkon `CanModify`.

## 5. Skema e bazës
- **Decision**: Mbahet `EnsureCreated`. Identity shton tabela dhe `Todos.OwnerId`; `EnsureCreated` nuk përditëson bazë ekzistuese, ndaj `todo.db` lokale duhet fshirë një herë (të dhëna zhvillimi).
- **Rationale**: Mos ndrysho strukturën pa nevojë; pa paketë shtesë (`EF Design`) as migrime.
- **Rrezik**: rekordet ekzistuese lokale humbasin; prandaj FR-013 vlen për bazë të re ose të ruajtur me mjete të jashtme. Për ruajtje do duhej kalim në migrime — jashtë fushës tani.
- **Alternatives**: Migrime EF (kërkon paketë dhe baseline).

## 6. Fshirja me konfirmim
- **Decision**: `GET Delete/{id}` shfaq faqe konfirmimi; `POST Delete/{id}` kryen fshirjen e përhershme pas kontrollit të lejes (FR-007a).

## 7. Siguri shtesë
- `returnUrl` kalon vetëm me `Url.IsLocalUrl` (kundër open redirect).
- Të gjitha POST me `ValidateAntiForgeryToken`; `[Bind]` për modelet e formave.
- Regjistrimi publik jep gjithmonë rolin `User`.

## 8. Testimi
- Projekt `tests/TodoApp.Tests` (xUnit). Paketat: `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, referencë te projekti kryesor. Testet e DB përdorin SQLite in-memory (pa paketë shtesë).
- Mbulohet: `CanModify` (pronar, jo-pronar, admin, pa pronar, anonim), `AdminSeeder` (me/pa konfigurim, idempotent, roli), `TodosController` (Create ruan pronarin), konfigurimi i Identity/cookie (lockout 5/5 min, fjalëkalim 8, seancë 8 orë, `AccessDeniedPath`) dhe mesazhet shqip të `IdentityErrorDescriber`.
- Controller-ët testohen me `ServiceCollection` reale dhe SQLite in-memory (pa paketë mocking); logjika e pastër testohet drejtpërdrejt.
