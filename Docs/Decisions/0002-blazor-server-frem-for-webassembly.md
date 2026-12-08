---
Status: Accepteret
Dato: 18.11.2026
Beslutningstager(e): Plenum
---

# 0002 - Blazor Server frem for WebAssembly

## Kontekst og problemstilling
Brugergrænsefladen skal laves i Blazor (casen 3.4.1). Blazor kan køre på
serveren eller i browseren (WebAssembly). Hvilken model passer til systemet?

## Overvejede muligheder
* Blazor Server
* Blazor WebAssembly 

## Beslutningsudfald
Valgt mulighed: **"Blazor Server"**, fordi UI'et kan kalde UseCase-laget direkte via dependency injection, og vi
undgår et separat Web API.

## Konsekvenser
* **Godt:** Enklere arkitektur og mindre kode på 5 uger
* **Godt:** Direkte adgang til EF Core og SQL Server på serveren.
* **Skidt:** Kræver konstant forbindelse mellem browser og server. Mister brugeren nettet, holder siden op med at fungere
* **Skidt:** DbContext lever i hele brugerens session, så vi bruger DbContextFactory (Se MADR-0003).

## Validering og kodeeksempel
Siderne bruger `@rendermode InteractiveServer`, og får use cases injected:

```razor
@rendermode InteractiveServer
@inject ICreateEmployeeUseCase CreateEmployeeUseCase
```

## Fordele og ulemper ved muligheder
### Blazor WebAssembly
* Fordel: Kører i browseren og belaster ikke serveren.
* Ulempe: Kan ikke tilgå databasen direkte. Kræver et ekstra Web API-projekt med DTO'er og HTTP-kald.




