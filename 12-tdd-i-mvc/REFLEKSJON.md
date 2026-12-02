# Arbeidslogg – Nytt behov: vis bare ufullførte oppdrag

## Før koding

Min forventning og begrunnelse:

## Forsøk

| Handling / testnavn | Forventet | Faktisk | Hva lærte jeg? |
| ------------------- | --------- | ------- | -------------- |

## Etterpå

Hvilken test feiler?
public void GetPending_MixedBoard_ReturnsOnlyIncompleteTask() //Test summary: total: 5; failed: 1; succeeded: 4; skipped: 0; duration: 5,3s
Hva forventer testen? at får verdi av liste i index 0, og at listen innholder single elmenter
Hva returnerer GetPending() akkurat nå? return new List<MissionTask>(); liste med oppgagene
Hvorfor består de andre testene? fordi de tester metoder som er ferdig behandlet,men ikke GetPending()

Kontroller at alle testene du har skrevet så langt, består.
Test summary: total: 7; failed: 0; succeeded: 7; skipped: 0; duration: 4,3s(etter endre metoden ) GetPending()

1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 4
   Ingen oppdrag.
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 1
   Tittel: Sjekk antenne
   Opprettet oppdrag 1.
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 1
   Tittel: Lad rover
   Opprettet oppdrag 2.
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 4
   1: Sjekk antenne [Venter]
   2: Lad rover [Venter]
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 3
   ID: 1
   Oppdraget er fullført.
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 4
   2: Lad rover [Venter]
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 2
   1: Sjekk antenne [Fullført]
   2: Lad rover [Venter]
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 3
   ID: 2
   Oppdraget er fullført.
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 4
   Ingen oppdrag.
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 2
   1: Sjekk antenne [Fullført]
   2: Lad rover [Fullført]
1. Legg til | 2. Vis alle | 3. Fullfør | 4. Vis ufullførte | 0. Avslutt
   Valg: 0

Test summary: total: 10; failed: 0; succeeded: 10; skipped: 0; duration: 2,5s

Hvorfor skal filtreringen ligge i MissionBoard i stedet for i MissionView?
Fordi Misson gar ansvar for det
Hvorfor skal GetPending() returnere en ny liste i stedet for å fjerne fullførte oppdrag fra den eksisterende listen?
Fordi vi trenger all oppdragene som er fullført nåe vi henter tavle

Hvorfor kan en test for tom tavle bestå selv om GetPending() ennå ikke er implementert riktig?
Fordi Get() før endre return liste av tavle som er tom.

Hvorfor trengte du ikke skrive en ny ShowTasks()-metode for menyvalg 4?
Fordi vi har en ,som return alle oppedragene
