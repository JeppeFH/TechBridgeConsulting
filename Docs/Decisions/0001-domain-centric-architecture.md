---
Status: Accepteret
Dato: 18.11.2026
Beslutningstager(e): Plenum i gruppen
---

# 0001 - Domain-Centric Architecture
# test
## Kontekst og problemstilling
Systemet indeholder mange forretningsregler. Prisberegning ud fra erfaringsfaktor og freelancesats,
sikring mod dobbeltbooking, kompetencetjek og valg af den bedst rabat. Reglerne skal kunne testes
uden en database og må ikke afhænge af, af om brugergrænsefladen er Blazor eller noget andet.
Casen kræver Domain-Centric Architecture med Application (Use Case for os), Domain, Infrastructure
og en UI.

Hvordan skal løsningen opdeles, så forretningslogikken er uafhængig af database og brugergrænsefladen?

## Beslutningsdrivere
* Casens krav om Domain-Centric Architecture
* Forretningsregler skal kunne unit testes uden SQL Server
* Lav kobling mellem lagene (Dependency Inversion fra SOLID)

## Overvejede muligheder
* 3-lags arkitektur (UI, forretningslag og Datalag)
* Domain-Centric Architecture

## Beslutningsudfald
Valgt mulighed: **"Domain-Centric Architecture"**, fordi domænet
står i centrum uden afhængigheder, og alle andre lag peger ind mod det.

Løsningen består af:
| Lag: | Ansvar: |
|---|---|
| Domain | Entiteter, valueobjects og forretningsregler. Ingen afhængigheder |
| UseCases | Applikations-laget. Én klasse pr. use case, som henter data, kalder domain og gemmer |
| Infrastructure | EF Core, repositories og repository-interfaces. |
| Facade | Kontrakten mellem UI og kernen: DTO'er og interfaces for use cases og queries |
| UI (TechBri..) | Blazor UI: Kender kun facade-interfaces og DTO'er |
| Unittests | Test af forretningsregler |

## Konsekvenser
* **Godt:** Domain har ingen projektreferencer så forretningsregler kan testes uden database
* **Godt:** Use cases kender kun repository-interfaces
* **Godt:** UI'et kalder kun interfaces fra Facade, så det ikke kan omgå valideringen i domain
* **Godt:** Gruppen kunne arbejde på hver deres feature (medarbejder, kunder, ydelser...m.fl.)

## Validering og kodeeksempel
Use cases:
får kun deres afhængigheder via constructoren (dependency injection)

```csharp
public class CreateEmployeeUseCase : ICreateEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;   // interface, ikke EmployeeRepository

    public CreateEmployeeUseCase(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }
}
```

## Fordele og ulemper ved muligheder
### Domain-centric Architecture
* Fordel: Forretningsreglerne er uafhængige af database og UI og kan testes isoleret.
* Ulempe:Flere projekter og flere filer pr. funktion. Tager længere tid at sætte op.

### 3-lags arkitektur
* Fordel: Velkendt fra 1. semester
* Ulempe: Forretningslaget afhænger af datalaget, så reglerne ikke kan testes uden database.
