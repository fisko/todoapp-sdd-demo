# Tasks: Autentikimi i përdoruesve

**Input**: Design documents nga `/specs/001-user-auth/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/routes.md

**Tests**: Kërkohen nga konstitucioni (parimi II): çdo funksion i ri ka teste xUnit.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: mund të bëhet paralelisht (skedarë të ndryshëm, pa varësi të papërfunduara)
- **[Story]**: US1–US4 sipas spec.md

## Phase 1: Setup

- [X] T001 Shto paketën `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.* te `TodoApp.csproj` dhe përjashto `tests\**` nga kompilimi (`<Compile Remove="tests\**" />`, po ashtu `Content`/`EmbeddedResource`/`None`)
- [X] T002 Krijo projektin xUnit `tests/TodoApp.Tests/TodoApp.Tests.csproj` (net10.0, `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, referencë te `TodoApp.csproj`)
- [X] T003 Fshi `todo.db` lokale dhe shto `todo.db*` te `.gitignore` nëse mungon; nis `dotnet user-secrets init` te `TodoApp.csproj`

---

## Phase 2: Foundational (bllokon të gjitha histori)

- [X] T004 [P] Krijo `Models/ApplicationUser.cs` (trashëgon `IdentityUser`)
- [X] T005 [P] Krijo `Services/TodoAuthorization.cs` me `CanModify(string? ownerId, string? userId, bool isAdmin)` (admin → po; pronar i njëjtë → po; pa pronar ose anonim → jo)
- [X] T006 Shto te `Models/TodoItem.cs` fushat `OwnerId` (string?) dhe `Owner` (navigim, `ApplicationUser?`)
- [X] T007 Ndrysho `Data/AppDbContext.cs` në `IdentityDbContext<ApplicationUser>`; konfiguro FK `Todos.OwnerId` me `OnDelete(SetNull)`
- [X] T008 Ndrysho `Program.cs`: `AddIdentity<ApplicationUser, IdentityRole>` (fjalëkalim min. 8 pa kërkesa tjera, email unik, lockout 5 përpjekje/5 min), cookie (`LoginPath=/Account/Login`, `AccessDeniedPath=/Account/AccessDenied`, 8 orë sliding, HttpOnly, `SecurePolicy=SameAsRequest`), `IdentityErrorDescriber` shqip (T030), `UseAuthentication()` para `UseAuthorization()`, regjistro `TodoAuthorization`
- [X] T030 [P] Krijo `Services/AlbanianIdentityErrorDescriber.cs` (trashëgon `IdentityErrorDescriber`) me mesazhe në shqip për email të dyfishtë, fjalëkalim të shkurtër, emër përdoruesi të pavlefshëm dhe lockout; përdore te T008 me `.AddErrorDescriber<...>()`
- [X] T031 [P] Teste te `tests/TodoApp.Tests/IdentityConfigurationTests.cs`: ndërto `ServiceCollection` si te `Program.cs` dhe verifiko lockout 5 përpjekje/5 min, fjalëkalim min. 8 pa kërkesa tjera, email unik, cookie 8 orë sliding, `AccessDeniedPath`, dhe mesazhet shqip të `AlbanianIdentityErrorDescriber`
- [X] T009 [P] Teste te `tests/TodoApp.Tests/TodoAuthorizationTests.cs`: pronar, jo-pronar, admin, rekord pa pronar, anonim

**Checkpoint**: baza ndërtohet (`dotnet build`), `CanModify` testohet.

---

## Phase 3: User Story 1 - Vizitori shikon listën (P1) 🎯 MVP

**Goal**: Lista publike; ndryshimet kërkojnë hyrje.
**Independent Test**: Pa u kyçur, `/Todos` shfaqet pa butona; `/Todos/Create` ridrejton te hyrja.

- [X] T010 [US1] Shto `[Authorize]` në klasën `Controllers/TodosController.cs` dhe `[AllowAnonymous]` te `Index`
- [X] T011 [US1] Përditëso `Views/Todos/Index.cshtml`: butonat Krijo/Ndrysho/Fshi/Toggle shfaqen vetëm kur përdoruesi është i kyçur dhe `CanModify` (injekto `TodoAuthorization`); mesazhe në shqip
- [X] T012 [US1] Ndërto dhe verifiko me `dotnet build`

---

## Phase 4: User Story 2 - Regjistrimi, hyrja, dalja (P1)

**Goal**: Regjistrim, hyrje dhe dalje funksionale me rregullat e spec-ut.
**Independent Test**: Regjistro, dil, hyr; email i dyfishtë dhe fjalëkalim i shkurtër refuzohen; 5 dështime bllokojnë 5 min.

- [X] T013 [P] [US2] Krijo `Models/AccountViewModels.cs` me `RegisterViewModel` (Email, Password min 8, ConfirmPassword) dhe `LoginViewModel` (Email, Password) me mesazhe validimi në shqip
- [X] T014 [US2] Krijo `Controllers/AccountController.cs`: `Register` (rol `User`, hyrje menjëherë), `Login` (`lockoutOnFailure: true`, mesazh i përgjithshëm, `returnUrl` vetëm lokal), `Logout` (POST), `AccessDenied` (GET, kthen View me status 403); çdo POST me `ValidateAntiForgeryToken`
- [X] T015 [P] [US2] Krijo `Views/Account/Register.cshtml`, `Views/Account/Login.cshtml` dhe `Views/Account/AccessDenied.cshtml` në shqip
- [X] T016 [US2] Përditëso `Views/Shared/_Layout.cshtml`: lidhjet Hyr/Regjistrohu për vizitorët, emaili dhe butoni Dil (POST me token) për të kyçurit
- [X] T017 [US2] Teste te `tests/TodoApp.Tests/AccountControllerTests.cs` (SQLite in-memory, `ServiceCollection` reale, pa paketë mocking): regjistrimi krijon përdorues me rolin `User`; email i dyfishtë refuzohet me mesazh shqip; hyrje e gabuar nuk zbulon fushën; `returnUrl` i jashtëm injorohet; `AccessDenied` kthen status 403

---

## Phase 5: User Story 3 - Përdoruesi menaxhon rekordet e veta (P2)

**Goal**: Krijim me pronar; ndryshim/fshirje vetëm të vetat; fshirje me konfirmim.
**Independent Test**: A krijon rekord; B merr 403 te Edit/Delete të tij.

- [X] T018 [US3] Ndrysho `Create` POST te `Controllers/TodosController.cs`: vendos `OwnerId` nga përdoruesi i kyçur (kurrë nga forma, `[Bind("Title,Notes")]` mbetet)
- [X] T019 [US3] Ndrysho `Edit` (GET/POST) dhe `Toggle`: kthe `NotFound` nëse mungon, `Forbid()` nëse `!CanModify`
- [X] T020 [US3] Shto `Delete` GET (faqe konfirmimi) dhe përditëso `Delete` POST me kontroll `CanModify`; krijo `Views/Todos/Delete.cshtml` në shqip dhe ridrejto butonin Fshi te faqja e konfirmimit
- [X] T021 [US3] Teste te `tests/TodoApp.Tests/TodosControllerTests.cs`: Create ruan pronarin; Edit/Toggle/Delete i huaj → `ForbidResult`; i vetë → ruhet; rekord inekzistent → `NotFound`

---

## Phase 6: User Story 4 - Administratori (P2)

**Goal**: Admini fillestar nga konfigurimi; ndryshon/fshin çdo rekord.
**Independent Test**: Me `InitialAdmin:*` të dhënë, admini hyn dhe fshin rekord të tjetrit; pa to, asnjë admin.

- [X] T022 [US4] Krijo `Data/AdminSeeder.cs`: krijon rolet `Admin` e `User`; nëse `InitialAdmin:Email` dhe `InitialAdmin:Password` ekzistojnë dhe përdoruesi nuk ekziston, e krijon me rol `Admin`; përndryshe log paralajmërim; idempotent; pa vlera në kod
- [X] T023 [US4] Thirr `AdminSeeder` te `Program.cs` pas `EnsureCreated`
- [X] T024 [US4] Teste te `tests/TodoApp.Tests/AdminSeederTests.cs`: krijon admin me konfigurim; pa konfigurim nuk krijon; ekzekutim i dyfishtë nuk dyfishon; rolet ekzistojnë; regjistrimi publik nuk jep `Admin`
- [X] T025 [US4] Teste te `TodosControllerTests.cs`: admini ndryshon e fshin rekord të tjetrit dhe rekord pa pronar

---

## Phase 7: Polish

- [X] T026 [P] Verifiko që `appsettings*.json` nuk përmbajnë sekrete dhe që asnjë fjalëkalim nuk është në kod (`git grep -i password`)
- [X] T027 Ekzekuto `dotnet build` dhe `dotnet test`; zgjidh çdo gabim
- [ ] T028 Ekzekuto skenarët e [quickstart.md](./quickstart.md) dorazi (vizitor, regjistrim, pronësi, admin, lockout, pa konfigurim)
- [ ] T029 Hap Pull Request nga dega e punës drejt `main` (jo commit direkt)

---

## Dependencies & Execution Order

- Phase 1 → Phase 2 → histori. Brenda Phase 2: T006 → T007 → T030 → T008 (T031 pas T008).
- US1 (T010–T012) varet vetëm nga Phase 2; US2 varet nga Phase 2 (T008); US3 varet nga US1 (T010) dhe US2 (hyrja për të testuar); US4 varet nga Phase 2 dhe US2.
- Renditja e rekomanduar: US1 → US2 → US3 → US4.

## Parallel Examples

- Phase 2: T004, T005, T030 paralelisht (T008 varet nga T030); pastaj T009 e T031 paralel me T006–T008.
- US2: T013 dhe T015 paralelisht.

## Implementation Strategy

- **MVP**: Phase 1–2 + US1 + US2 (lista publike me hyrje/regjistrim).
- Pastaj US3 (pronësia), US4 (admini), Polish. Verifiko me `dotnet build` pas çdo faze.

## Phase 8: Convergence

- [X] T032 Shto teste te `tests/TodoApp.Tests/AccessControlAttributesTests.cs` që verifikojnë me reflektim: `TodosController` ka `[Authorize]`, vetëm `Index` ka `[AllowAnonymous]`, dhe çdo POST action te `TodosController` dhe `AccountController` ka `[ValidateAntiForgeryToken]` per FR-001, FR-008, SC-002, Constitution II, IV (partial)
- [X] T033 Trajto skadimin e anti-forgery token gjatë plotësimit të formës: kur validimi dështon, ridrejto te `/Account/Login` në vend të 400 (p.sh. `IAntiforgeryPolicy`/`AutoValidateAntiforgeryToken` me handler ose middleware te `Program.cs`) dhe shto test per Edge Case "seanca skadon gjatë plotësimit të formës" (missing)
- [X] T034 Shfaq faqe "nuk u gjet" në shqip për rekord inekzistent: shto `UseStatusCodePagesWithReExecute` te `Program.cs` dhe pamje për 404 te `Views/Shared/` per Edge Case "rekord që nuk ekziston" (partial)
- [X] T035 Zgjero kontrollin e sekreteve te T026 për historinë e repos (`git log -S` për fjalëkalime/çelësa) per SC-004, Constitution III (partial)
- [X] T036 Përcakto dhe testo rastin kur `InitialAdmin:Email` ekziston si përdorues i zakonshëm te `Data/AdminSeeder.cs` (p.sh. e ngre në `Admin` ose e injoron me paralajmërim) dhe dokumento vendimin te `research.md` per FR-009 (partial)

## Phase 9: Convergence

- [ ] T037 Shto test te `tests/TodoApp.Tests/AccountControllerTests.cs` për `AccountController.Logout` (dal → ridrejtim te lista, përdoruesi kthehet në vizitor) per US2/AC4, FR-003, Constitution II (partial)
- [ ] T038 Shto test te `tests/TodoApp.Tests/` për `HomeController.Status` (vendos `ViewData["Code"]` dhe kthen `ViewResult`) per Edge Case "rekord që nuk ekziston", Constitution II (partial)
