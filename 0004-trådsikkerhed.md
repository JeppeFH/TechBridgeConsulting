---
Status: [Foreslået | Accepteret | Afvist | Udfaset | Erstattet af [ADR-XXXX](000X-filnavn.md)]
Dato: [DD-MM-ÅÅÅÅ]
Beslutningstager(e): [Navn eller rolle]
---

# [Nummer] - [Titel]

## Kontekst og problemstilling
[Beskriv konteksten og problemstillingen i to til tre sætninger. Det kan være en fordel at formulere problemet som et spørgsmål. Hvilke forretningsmæssige eller tekniske krav driver denne beslutning?]

## Beslutningsdrivere
* [Driver 1, f.eks. ydeevne]
* [Driver 2, f.eks. nem vedligeholdelse og læsbarhed]
* [Driver X, osv...]

## Overvejede muligheder
* [Mulighed 1]
* [Mulighed 2]
* [Mulighed X osv...]

## Beslutningsudfald
Valgt mulighed: **"[Mulighed X]"**, fordi [begrundelse – f.eks. det giver den bedste testbarhed og minimal kompleksitet].

## Konsekvenser
* **Godt:** [Positiv konsekvens, f.eks. koden er afkoblet og nem at unit-teste.]
* **Godt:** [Positiv konsekvens, f.eks. ingen ekstra NuGet-pakker at vedligeholde.]
* **Skidt:** [Negativ konsekvens, f.eks. lidt mere boilerplate-kode ved oprettelse af nye handlers.]


## Validering og kodeeksempel
[Beskriv hvordan beslutningen håndhæves (f.eks Code Reviews), og vis et kort kodeeksempel på den valgte implementering.]

```csharp
[indsæt kode eksempel]
```

## Fordele og ulemper
### [Mulighed 1, f.eks. Blazor WebAssembly]
* Fordel: [f.eks. kører i browseren og belaster ikke serveren)]
* Ulempe: [f.eks. kan ikke tilgå databasen direkte. Kræver....]
