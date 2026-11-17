# TechBridgeConsulting

TechBridge Bookingsystem

Bookingsystem til konsulenthuset TechBridge Consulting. 
Systemet holder styr på kunder, medarbejdere, ydelser, bookinger, priser, rabatter og fakturering og afløser virksomhedens regneark og whiteboard.

Projektet er udviklet som eksamensprojekt på 2. semester af datamatikeruddannelsen, UCL Erhvervsakademi og Professionshøjskole, i perioden 6. november til 11. december 2026.

Funktionalitet:
Kundekartotek med søgning, noter og bookinghistorik
Medarbejdere med erfaringsniveau, kompetencer og freelancer-markering
Booking af ydelser med sikring mod dobbeltbooking og kompetencetjek
Automatisk prisberegning ud fra erfaringsfaktor, freelancesats og rejsegebyr
Automatisk valg af den bedste rabat (stamkunderabat og kampagner), beregnet parallelt og trådsikkert

Den fulde liste over features og user stories findes i backloggen.

Arkitektur:
Løsningen følger Domain-Centric Architecture. Forretningslogikken ligger i centrum, og alle afhængigheder peger ind mod Domain.
