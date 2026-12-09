# UI Contract: Rrugët dhe lejet

| Rruga | Metoda | Qasja | Sjellja |
|-------|--------|-------|---------|
| `/Todos` | GET | Të gjithë | Lista e plotë; butonat vetëm kur `CanModify` |
| `/Todos/Create` | GET/POST | Kyçur | POST ruan me `OwnerId` = përdoruesi; fushat: `Title`, `Notes` |
| `/Todos/Edit/{id}` | GET/POST | Pronari ose Admin | I huaj → 403; mungon → 404 |
| `/Todos/Toggle/{id}` | POST | Pronari ose Admin | Si Edit |
| `/Todos/Delete/{id}` | GET | Pronari ose Admin | Faqe konfirmimi |
| `/Todos/Delete/{id}` | POST | Pronari ose Admin | Fshirje e përhershme, ridrejtim te lista |
| `/Account/Register` | GET/POST | Anonim | Fushat: `Email`, `Password`, `ConfirmPassword`; krijon rol `User`, hyn menjëherë |
| `/Account/Login` | GET/POST | Anonim | Fushat: `Email`, `Password`, `returnUrl` (vetëm lokal); mesazh i përgjithshëm gabimi; bllokim pas 5 dështimeve për 5 min |
| `/Account/AccessDenied` | GET | Të gjithë | Faqe në shqip me status 403 (destinacioni i `Forbid()`) |
| `/Account/Logout` | POST | Kyçur | Del dhe ridrejton te lista |

Anonim te rruga e mbrojtur → ridrejtim te `/Account/Login`. Të gjitha POST kërkojnë anti-forgery token. Tekstet në shqip.
