---
Status: Udkast (ikke foreslået endnu)
Dato: 18.11.2026
Beslutningstager(e): Jeppe
---

# 0003 - AddDbContextFactory frem for AddDbContext

## Kontekst og problemstilling
Systemet bruger Entity Framwork Core til at gemme data i SQL server, og har en brugergrænseflade
i Blazor Server (jf. MADR-0002). Normalt registreres DbContext med AddDbContext, som giver én instans
pr. scope. I et almindeligt web-API er et scope én HTTP-forespørgsel, men i Blazor Server er et scope
hele brugerens session (et circuit). Den samme DbContext deles derfor af alt hvad brugeren gør, så længe
fanen er åben.

En DbContext kan kun gøre én ting af gangen. DbContext holder styr på én samtale med databasen
ad gangen. Starter man en ny forespørgsel, mens den forrige stadig kører på den samme instans,
kaster EF Core en fejl. Det er det "ikke trådsikker" betyder: to ting må ikke bruge samme instans
samtidig. Det giver fejl, hvis to operationer rammer samme instans samtidig, f.eks. når:

- en side indlæser flere lister på én gang i OnInitializedAsync,
- brugeren klikker hurtigt to gange på en knap,
- rabatberegnerne afvikles parallelt og henter data fra databasen.

Casen beskriver "DbContext i EF Core er ikke trådsikker, indlæst de data, rabatberegnerne skal bruge
før den parallelle beregning, eller brug separate contexts".

Hvordan skal DbContext oprettes og bruges, så databaseadgangen er korrekt, også når flere operationer
kører samtidig?

## Beslutningsdrivere
* Korrekthed ved samtidige operationer (ingen "second operation-fejl"
* Casens krav om korrekt håndtering af samtidighed og DbContext
* Løsningen skal være enkel at forstå og forklare for hele vores gruppe

## Overvejede muligheder
* AddDbContext
* AddDbContextFactory

## Beslutningsudfald
AddDbContextFactory, fordi hver databaseoperation får sin egen DbContext, som lukkes når operationer
er færdig. To operationer kan derfor aldrig dele instans, og der hentes altid "frisk" data.

## Konsekvenser
* **Godt:** Fordi samtidige operationer ikke kan ramme sammen med DbContext.
* **Godt:** Fordi hver operation henter aktuel data, og hukommelsen frigives løbende.
* **Skidt:** Fordi tilgangen er ny for gruppen.


## Validering og kodeeksempel
[Beskriv hvordan beslutningen håndhæves (f.eks Code Reviews), og vis et kort kodeeksempel på den valgte implementering.]

```csharp
[indsæt kode eksempel]
```

## Fordele og ulemper
### [Mulighed 1, f.eks. Blazor WebAssembly]
* Fordel: [f.eks. kører i browseren og belaster ikke serveren)]
* Ulempe: [f.eks. kan ikke tilgå databasen direkte. Kræver....]
