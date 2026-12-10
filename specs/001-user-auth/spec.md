# Feature Specification: Autentikimi i përdoruesve

**Feature Branch**: `001-user-auth`

**Created**: 2026-12-09

**Status**: Draft

**Input**: User description: "Shto autentikim në aplikacion. Vizitorët e paregjistruar mund vetëm të shohin listën. Përdoruesit e regjistruar mund të krijojnë, ndryshojnë dhe fshijnë rekordet e tyre. Një administrator mund të ndryshojë dhe fshijë rekordet e të gjithëve. Përdoruesi mund të regjistrohet, të hyjë dhe të dalë. Çdo rekord i ri ruan kush e ka krijuar. Aplikacioni duhet të ketë një administrator fillestar, por pa fjalëkalim të shkruar në kod."

## Clarifications

### Session 2026-12-09

- Q: Kur një përdorues i kyçur hap listën, a i sheh rekordet e të gjithëve apo vetëm të tijat? → A: Të gjithë e shohin listën e plotë; butonat ndryshim/fshirje shfaqen vetëm te rekordet e veta (administratori te të gjitha).
- Q: Çfarë kërkesash minimale duhet të plotësojë fjalëkalimi? → A: Minimumi 8 karaktere, pa kërkesa të tjera.
- Q: Pas sa përpjekjesh të dështuara hyrjeje dhe për sa kohë bllokohet llogaria? → A: 5 përpjekje të dështuara → bllokim 5 minuta.
- Q: Sa kohë mbetet i kyçur përdoruesi pas hyrjes? → A: 8 orë pa aktivitet.
- Q: Si fshihet një rekord (përhershëm, me konfirmim, apo i butë)? → A: Fshirje e përhershme, me faqe konfirmimi para saj (për të gjithë).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Vizitori shikon listën (Priority: P1)

Një vizitor i paregjistruar hap aplikacionin dhe sheh listën e rekordeve, pa mundësi ndryshimi.

**Why this priority**: Është pika e hyrjes; mbron të dhënat duke lejuar vetëm leximin.

**Independent Test**: Hap listën pa u kyçur; rekordet shfaqen, nuk ka butona krijimi/ndryshimi/fshirjeje, dhe adresat e tyre drejtpërdrejt ridrejtojnë te hyrja.

**Acceptance Scenarios**:

1. **Given** një vizitor i paregjistruar, **When** hap listën, **Then** sheh të gjitha rekordet dhe asnjë veprim ndryshimi.
2. **Given** një vizitor i paregjistruar, **When** hap drejtpërdrejt faqen e krijimit, ndryshimit ose fshirjes, **Then** ridrejtohet te hyrja.

---

### User Story 2 - Regjistrimi, hyrja dhe dalja (Priority: P1)

Një person krijon llogari, hyn me të dhënat e tij dhe del kur dëshiron.

**Why this priority**: Pa identitet nuk mund të ekzistojnë pronësia dhe lejet.

**Independent Test**: Regjistro llogari të re, dil, hyr përsëri me të njëjtat të dhëna.

**Acceptance Scenarios**:

1. **Given** të dhëna të vlefshme regjistrimi, **When** personi dërgon formën, **Then** krijohet llogaria dhe ai hyn në aplikacion.
2. **Given** një email i përdorur tashmë, **When** dërgohet regjistrimi, **Then** shfaqet mesazh gabimi në shqip dhe llogaria nuk krijohet.
3. **Given** një përdorues i regjistruar, **When** jep të dhëna të gabuara hyrjeje, **Then** refuzohet me mesazh të përgjithshëm që nuk zbulon cila fushë është e gabuar.
4. **Given** një përdorues i kyçur, **When** del, **Then** kthehet në gjendje vizitori.

---

### User Story 3 - Përdoruesi menaxhon rekordet e veta (Priority: P2)

Një përdorues i kyçur krijon rekorde dhe mund t'i ndryshojë e fshijë vetëm ato që ka krijuar vetë.

**Why this priority**: Vlera kryesore për përdoruesit e regjistruar.

**Independent Test**: Dy përdorues krijojnë nga një rekord; secili mund të ndryshojë/fshijë vetëm të tijin.

**Acceptance Scenarios**:

1. **Given** një përdorues i kyçur, **When** krijon rekord, **Then** rekordi ruhet me krijuesin e tij.
2. **Given** një rekord i përdoruesit A, **When** përdoruesi B tenton ta ndryshojë ose fshijë (edhe me adresë direkte), **Then** veprimi refuzohet.
3. **Given** rekordi i vet, **When** përdoruesi e ndryshon ose fshin, **Then** ndryshimi ruhet.

---

### User Story 4 - Administratori menaxhon çdo rekord (Priority: P2)

Administratori mund të ndryshojë dhe fshijë rekordet e të gjithëve; aplikacioni ka një administrator fillestar pa fjalëkalim në kod.

**Why this priority**: Moderim dhe pastrim i të dhënave.

**Independent Test**: Nis aplikacionin me fjalëkalimin fillestar të dhënë nga jashtë; administratori ndryshon e fshin rekord të një përdoruesi tjetër.

**Acceptance Scenarios**:

1. **Given** administrator i kyçur, **When** ndryshon ose fshin rekord të dikujt tjetër, **Then** veprimi lejohet.
2. **Given** aplikacioni nis për herë të parë me kredencialet e administratorit të dhëna nga jashtë kodit, **When** administratori hyn, **Then** hyrja pranohet.
3. **Given** që kredencialet fillestare nuk janë dhënë, **When** aplikacioni nis, **Then** nuk krijohet administrator me fjalëkalim të paracaktuar dhe jepet paralajmërim.
4. **Given** regjistrimi publik, **When** dikush regjistrohet, **Then** merr rolin e zakonshëm, kurrë administrator.

---

### Edge Cases

- Rekordet ekzistuese pa krijues: trajtohen si pa pronar; vetëm administratori mund t'i ndryshojë/fshijë.
- Përdoruesi hap adresë ndryshimi të një rekordi që nuk ekziston: faqe "nuk u gjet".
- Fjalëkalim më i shkurtër se 8 karaktere ose fusha bosh: refuzohet me mesazh të qartë (validim edhe në server).
- Seanca skadon gjatë plotësimit të formës: ridrejtim te hyrja.
- Pas 5 përpjekjesh të dështuara hyrjeje, llogaria bllokohet për 5 minuta.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Sistemi MUST lejojë vizitorët e paregjistruar vetëm të shohin listën e rekordeve.
- **FR-001a**: Përdoruesit e kyçur MUST shohin listën e plotë; veprimet ndryshim/fshirje shfaqen vetëm te rekordet e veta (administratori: te të gjitha).
- **FR-002**: Sistemi MUST lejojë një person të regjistrohet me email dhe fjalëkalim (minimumi 8 karaktere, pa kërkesa të tjera), me email unik.
- **FR-003**: Sistemi MUST lejojë hyrjen dhe daljen e përdoruesve; seanca skadon pas 8 orësh pa aktivitet.
- **FR-004**: Përdoruesit e kyçur MUST mund të krijojnë rekorde.
- **FR-005**: Sistemi MUST ruajë për çdo rekord të ri krijuesin e tij.
- **FR-006**: Përdoruesit MUST mund të ndryshojnë dhe fshijnë vetëm rekordet e veta.
- **FR-007**: Administratori MUST mund të ndryshojë dhe fshijë rekordet e të gjithëve.
- **FR-007a**: Fshirja e një rekordi MUST të jetë e përhershme dhe MUST kërkojë konfirmim në një faqe para kryerjes (për të gjithë rolet).
- **FR-008**: Sistemi MUST zbatojë lejet në server, jo vetëm duke fshehur butona.
- **FR-009**: Sistemi MUST ketë administrator fillestar, kredencialet e të cilit vijnë nga jashtë kodit dhe repos; asnjë fjalëkalim nuk shkruhet në kod ose konfigurim të ruajtur.
- **FR-010**: Fjalëkalimet MUST ruhen vetëm të hash-uara, kurrë në tekst të lexueshëm.
- **FR-011**: Regjistrimi publik MUST krijojë vetëm përdorues të zakonshëm.
- **FR-012**: Të gjitha hyrjet MUST validohen në server; mesazhet (përfshirë gabimet e regjistrimit dhe hyrjes) dhe butonat janë në shqip.
- **FR-013**: Rekordet ekzistuese pa krijues MUST mbeten të dukshme dhe të menaxhueshme nga administratori.

### Key Entities

- **Përdoruesi**: person me identitet (email), fjalëkalim të mbrojtur dhe rol (i zakonshëm ose administrator).
- **Rekordi (Todo)**: element i listës; lidhet me përdoruesin që e ka krijuar (opsional për rekordet e vjetra).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Një person regjistrohet dhe hyn në më pak se 1 minutë.
- **SC-002**: 100% e përpjekjeve të vizitorëve për të krijuar, ndryshuar ose fshirë refuzohen.
- **SC-003**: 100% e përpjekjeve të një përdoruesi për të prekur rekordin e dikujt tjetër refuzohen, ndërsa administratori kryen të njëjtat veprime me sukses.
- **SC-004**: Asnjë fjalëkalim ose çelës nuk gjendet në kod ose në historinë e repos.
- **SC-005**: 100% e rekordeve të reja kanë krijuesin e regjistruar.

## Assumptions

- Identifikimi bëhet me email dhe fjalëkalim; nuk ka hyrje me shërbime të jashtme.
- Fjalëkalimi i administratorit fillestar jepet nga mjedisi (p.sh. user-secrets ose variabël mjedisi) gjatë nisjes.
- Rekordet ekzistuese para kësaj veçorie mbeten pa krijues kur baza ekzistuese ruhet; supozimi vlen për bazë të re, sepse skema e re krijohet nga e para dhe `todo.db` lokale e vjetër fshihet (shih plan.md).
- Rikuperimi i fjalëkalimit, verifikimi i emailit dhe menaxhimi i roleve nga UI janë jashtë fushës.
- Lista është publike për të gjithë vizitorët.
