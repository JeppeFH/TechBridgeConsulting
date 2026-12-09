---
Status: Accepteret
Dato: 20.11.2026
Beslutningstager(e): Tina
---

# 0005 - id og nummer

## Kontekst og problemstilling
Når den administrative bruger skal anvende systemet er det nemmere for brugeren at skulle
forholde sig til et int (f.eks. 1001) fremfor et guid (f.eks. 550e8400-e29b-41d4-a716-446655440000).
På baggrund af det valgte vi at tilføje et int EmployeeNumber, ServiceNumber osv. som kunne benyttes
i UI'en til at identificere forskelligt data.

## Beslutningsdrivere
* Overskuelig nummering for den administrative bruger
* Id'et skal kunne oprettes i domænet, før entiteten gemmes
* Numrene må ikke kunne gå igen.

## Beslutningsudfald
Valgt mulighed: **"Guid id & int nummer"**, fordi entiteten selv laver sit id med `Guid.NewGuid()`
i constructoren, så domænet ikke er afhængigt af databasen. Nummeret laves af en sekvens i SQL Server,
så to brugere aldrig får samme nummer.

## Konsekvenser
* **Godt:** Brugeren ser korte numre (f.eks. medarbejder 1001) i stedet for lange Guids. 
* **Godt:** Sekvensen er atomisk i databasen og har et unikt indeks, så numre ikke kan gå igen.
* **Skidt:** To identifikationer pr. entitet. Man skal vide at Guid bruges internt og nummeret i UI.

## Validering og kodeeksempel
### AppDbContext.cs
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("EmployeeNumbers").StartsAt(1001).IncrementsBy(1);
        modelBuilder.HasSequence<int>("CustomerNumbers").StartsAt(1001).IncrementsBy(1);
        modelBuilder.HasSequence<int>("ServiceNumbers").StartsAt(1).IncrementsBy(1);
        modelBuilder.HasSequence<int>("ProductNumbers").StartsAt(1).IncrementsBy(1);
        modelBuilder.HasSequence<int>("BookingNumber").StartsAt(1001).IncrementsBy(1);
    }
```

### EmployeeConfiguration.cs
```csharp
builder.Property(b => b.BookingNumber).
        HasDefaultValueSql("NEXT VALUE FOR BookingNumber");

        builder.HasIndex(b => b.BookingNumber).IsUnique();
```


## Fordele og ulemper ved muligheder
### Udelukkende Guid id
* Fordel: Kun én identifikation, enklere model.
* Ulempe: Ulæselige numre i UI'et. Hvis kunden har brug for Booking-identifikation via telefonen skal administrative bruger benytte Guid.
