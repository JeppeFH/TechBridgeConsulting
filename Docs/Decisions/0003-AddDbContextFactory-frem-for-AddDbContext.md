---
Status: Accepteret
Dato: 18.11.2026
Beslutningstager(e): Plenum
---

# 0003 - AddDbContextFactory frem for AddDbContext

## Kontekst og problemstilling
Systemet bruger EF Core til at gemme data i SQL server, og har en brugergrænseflade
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

Casen beskriver "DbContext i EF Core er ikke trådsikker, indlæs de data, rabatberegnerne skal bruge
før den parallelle beregning, eller brug separate contexts".

Hvordan skal DbContext oprettes og bruges, så databaseadgangen er korrekt, også når flere operationer
kører samtidig?

## Beslutningsdrivere
* Korrekthed ved samtidige operationer (ingen "second operation-fejl")
* Casens krav om korrekt håndtering af samtidighed og DbContext
* Løsningen skal være enkel at forstå og forklare for hele vores gruppe

## Overvejede muligheder
* AddDbContext
* AddDbContextFactory

## Beslutningsudfald
AddDbContextFactory, fordi hver databaseoperation får sin egen DbContext, som lukkes når operationer
er færdig. To operationer kan derfor aldrig dele instans, og der hentes altid "frisk" data.

## Konsekvenser
* **Godt:** Samtidige operationer ikke kan ramme sammen med DbContext.
* **Godt:** Hver operation henter aktuel data, og hukommelsen frigives løbende.
* **Skidt:** Tilgangen er ny for hele gruppen
* **Skidt:* Update skal hente entiteten igen (`existing`) og overføre ændringerne, fordi EF Core ikke den mellem kald.


## Validering og kodeeksempel
Alle repositories opretter deres egen DbContext med `using`, så den lukkes når metoden er færdig.
Factory registreres i /Infrastructure/ServiceRegistrations.cs.

```csharp
services.AddDbContextFactory<AppDbContext>(options => options.UseSqlServer(connectionString));

public async Task<EmployeeEntity?> GetById(Guid employeeId)
{
    using AppDbContext context = _contextFactory.CreateDbContext();   // ny context pr. operation

    return await context.Employees
        .AsNoTracking()
        .Include(e => e.Competencies)
        .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
}
```

## Fordele og ulemper ved muligheder
### AddDbContextFactory
* Fordel: Ny instans pr. operation, så der aldrig er samtidige kald på samme context.
* Ulempe: EF kan ikke huske ændringer mellem kald. Ved opdatering skal repository derfor
hente entiteten igen (`existing`) og overføre ændringerne via domænemetoderne.

### AddDbContext
* Fordel: Standardmåden. EF Core holder styr på ændringer på tværs af flere kald.
* Ulempe: I Blazor Server deles én instans af hele brugerens session. Det giver fejl ved
samtidige operationer. Data kan blive forældede og hukommelseforbruget vokser.

