# Quickstart: Validimi i autentikimit

## Përgatitje (lokalisht)
1. Fshi `todo.db` ekzistues (skema e re; shih [research.md](./research.md) pika 5).
2. Vendos admini fillestar me user-secrets (vlerat nuk futen në repo):
   - `dotnet user-secrets init`
   - `dotnet user-secrets set "InitialAdmin:Email" "<email>"`
   - `dotnet user-secrets set "InitialAdmin:Password" "<fjalëkalim>"`
   - Në Azure: App Settings `InitialAdmin__Email` dhe `InitialAdmin__Password`.
3. `dotnet build` dhe `dotnet test`.
4. `dotnet run`.

## Skenarët
- **Vizitor**: hap `/Todos` → sheh listën pa butona; `/Todos/Create` ridrejton te hyrja.
- **Regjistrim/hyrje/dalje**: regjistrohu me fjalëkalim ≥ 8 karaktere; dil; hyr. Email i dyfishtë dhe fjalëkalim i shkurtër japin mesazh në shqip.
- **Pronësi**: përdoruesi A krijon rekord; B nuk sheh butona për të dhe hapja direkte e `/Todos/Edit/{id}` jep 403.
- **Admin**: hyr me adminin fillestar; ndrysho dhe fshi rekord të A (me faqe konfirmimi).
- **Lockout**: 5 fjalëkalime të gabuara → hyrja bllokohet 5 minuta.
- **Pa konfigurim**: nise pa `InitialAdmin:*` → paralajmërim në log, asnjë admin.

Rruga dhe lejet: [contracts/routes.md](./contracts/routes.md). Entitetet: [data-model.md](./data-model.md).
