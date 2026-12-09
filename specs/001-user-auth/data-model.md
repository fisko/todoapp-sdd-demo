# Data Model: Autentikimi i përdoruesve

## ApplicationUser (i ri, trashëgon `IdentityUser`)
- Id (string), Email (unik, i detyrueshëm), UserName (= email), PasswordHash, fusha lockout (të Identity).
- Roli përmes tabelave të Identity: `Admin` ose `User`.
- Validime: email i vlefshëm; fjalëkalim minimumi 8 karaktere.

## TodoItem (ndryshohet)
- Ekzistuese: Id, Title (≤100, e detyrueshme), Notes (≤500), IsDone, CreatedAt.
- Të reja: `OwnerId` (string?, FK te `ApplicationUser`, opsionale), `Owner` (navigim).
- Fshirja e përdoruesit: `OwnerId` vendoset null (`SetNull`); rekordet nuk humben.
- `OwnerId` vendoset vetëm nga serveri (nga përdoruesi i kyçur), kurrë nga forma (`[Bind("Title,Notes")]`).

## Rregulla leje
| Aktori | Shikon listën | Krijon | Ndryshon/Fshin |
|--------|---------------|--------|----------------|
| Vizitor | Po | Jo | Jo |
| User | Po | Po | Vetëm `OwnerId == vetja` |
| Admin | Po | Po | Të gjitha |
| Rekord pa pronar | Po | — | Vetëm Admin |

## Tabelat e Identity
`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens` — krijohen automatikisht nga `EnsureCreated`.
