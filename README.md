# TechBridge Consulting – Bookingsystem

Bookingsystem til konsulenthuset TechBridge Consulting. Systemet samler kunder, medarbejdere, ydelser, produkter, kampagner og bookinger ét sted og erstatter virksomhedens regneark og whiteboard.

## Funktionalitet

- **Kundekartotek** med CVR-validering, noter, søgning og visning af stamkundeniveau
- **Medarbejderkartotek** med erfaringsniveau, kompetencer og freelancer-markering
- **Ydelses- og produktkatalog** med standardtimepris og pris
- **Booking** med kompetencetjek og sikring mod dobbeltbooking af medarbejdere
- **Automatisk prisberegning** ud fra erfaringsfaktor, freelancesats og rejsegebyr ved on-site
- **Kampagnestyring** med sæsonkampagner for udvalgte ydelser i en periode
- **Automatisk valg af den bedste rabat** mellem stamkunderabat og kampagnerabat, beregnet parallelt og trådsikkert

## Teknologi

- C# / .NET 10
- Blazor Server
- Entity Framework Core 10
- SQL Server (LocalDB)
- xUnit

## Arkitektur

Løsningen følger Domain-Centric Architecture. Forretningslogikken ligger i centrum, og afhængighederne peger ind mod Domain.

| Projekt | Ansvar |
|---|---|
| `Domain` | Entiteter, value objects og forretningsregler, herunder pris- og rabatberegning |
| `UseCases` | Én klasse pr. use case og query samt mappers fra entiteter til DTO'er |
| `Facade` | Interfaces og DTO'er, som brugergrænsefladen kommunikerer gennem |
| `Infrastructure` | EF Core, `AppDbContext`, repositories, konfigurationer og migrationer |
| `TechBridgeConsulting` | Blazor Server-brugergrænsefladen |
| `UnitTests` | Unit tests af forretningsregler og use cases |

Centrale arkitekturbeslutninger er dokumenteret som Architecture Decision Records i [`Docs/Decisions`](Docs/Decisions).


## Kom i gang

### Forudsætninger

- Visual Studio 2026 med arbejdsbelastningen **ASP.NET og webudvikling** (indeholder .NET 10 SDK)
- **SQL Server Express LocalDB**, som følger med Visual Studio under **Datalagring og -behandling**

### 1. Hent projektet
Klon repositoriet eller udpak zip-filen, og åbn `TechBridgeConsulting.slnx` i Visual Studio.

### 2. Opret databasen
1. Byg løsningen (**Ctrl + Shift + B**).
2. Sæt `TechBridgeConsulting` som startprojekt (højreklik på projektet → **Set as Startup Project**).
3. Åbn **Tools → NuGet Package Manager → Package Manager Console**.
4. Vælg `Infrastructure` som **Default project** i dropdown-menuen øverst i konsollen.
5. Kør:

```powershell
Update-Database
```

Databasen `TechBridgeConsulting` oprettes nu i `(localdb)\MSSQLLocalDB` ud fra forbindelsesstrengen i `TechBridgeConsulting/appsettings.json`.

### 3. Start systemet

Tryk **F5** eller **Ctrl + F5**. Brugergrænsefladen åbner i browseren på startsiden med bookinger.

Databasen er som udgangspunkt tom. En booking kræver en kunde, en ydelse og en medarbejder med den rette kompetence.
