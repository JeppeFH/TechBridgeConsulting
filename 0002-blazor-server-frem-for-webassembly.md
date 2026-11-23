---
Status: Accepteret
Dato: 18.11.2026
Beslutningstager(e): Plenum i gruppen
---

# 0002 - Blazor Server frem for WebAssembly

## Kontekst og problemstilling:
Brugergrænsefladen skal laves i Blazor (casen p. 3.4.1). Blazor kan køre på
serveren eller i browseren (WebAssembly). Hvilken model passer til systemet?

## Overvejede muligheder:
* Blazor Server
* Blazor WebAssembly 

## Beslutningsudfald:
Valgt: Blazor Server: fordi UI'et kan kalde UseCase-laget direkte via dependency injection, og vi
undgår et separat Web API.

## Konsekvenser:
* **Godt:** Enklere arkitektur og mindre kode på 5 uger
* **Godt:** Direkte adgang til EF Core og SQL Server på serveren.
* **Skidt:** Kræver konstant forbindelse til databasen.
* **Skidt:** DbContext lever i hele brugerens session, så vi bruger DbContext (Se MADR-0003).

## Fordele og ulemper:
### Blazor WebAssembly
* Fordel: Kører i browseren og belaster ikke serveren.
* Ulempe: Kan ikke tilgå databasen direkte. Kræver et ekstra Web API-projekt med DTO'er og HTTP-kald.




