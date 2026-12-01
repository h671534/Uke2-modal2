# Arbeidslogg – Kontrolleren: koble sammen en hel konsollapp

## Før koding

Min forventning og begrunnelse:

## Forsøk

| Handling / testnavn | Forventet | Faktisk | Hva lærte jeg? |
| ------------------- | --------- | ------- | -------------- |

## Etterpå

1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 2
   Ingen oppdrag.
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 1
   Tittel: Sjekk antenne
   Opprettet oppdrag 1.
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 2
   1: Sjekk antenne [Venter]
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 3
   ID: 1
   Oppdrag 1 fullført.
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 2
   1: Sjekk antenne [Fullført]
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 3
   ID: abc
   ID må være et heltall.
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 3
   ID: 99
   Fant ikke oppdraget.
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 2
   1: Sjekk antenne [Fullført]
1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 9
   Ukjent menyvalg.

Menyvalg er fortsatte etter ugyldig input.

1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt
   Valg: 0

Tenk gjennom:

Hvem leser ID-en fra brukeren? string id = \_view.ReadInput("ID: ");
Hvem gjør teksten om til et heltall? int.TryParse(id, out int taskId) convert text til heltall
Hvem avgjør om oppdraget finnes? Complete(taskId)
Hvem endrer oppdragets tilstand? ShowMessage Add complet(id)
Hvem viser resultatet til brukeren? ShowMessage

1. View (visning): Viser et tekstfelt eller en meny der brukeren skriver inn ID-en til oppdraget.

2. Controller (kontroller): Leser ID-en fra brukeren og gjør teksten om til et heltall (int).

3. Model (modell): Sjekker om oppdraget med den aktuelle ID-en finnes, og endrer oppdragets tilstand dersom det finnes.

4. Controller (kontroller): Mottar resultatet fra modellen og bestemmer hva som skal vises videre.

5. View (visning): Viser resultatet til brukeren, for eksempel om oppdraget ble funnet og om tilstanden ble endret.

Hvem leser ID-en? View og Controller.

Hvem gjør teksten om til et heltall? Controller.

Hvem avgjør om oppdraget finnes? Model.

Hvem endrer oppdragets tilstand? Model.

Hvem viser resultatet? view

Hva som skjedde da du prøvde menyvalg 3 før implementasjonen.
Fullføring er ikke koblet til ennå.

Hvordan du brukte TryParse til å håndtere ugyldig input.

if (!int.TryParse(id, out int taskId)) \ byter hvis ikke convetr

Hva du endret i CompleteTask().
if (!int.TryParse(id, out int taskId))
{
\_view.ShowMessage("ID må være et heltall.");
return;
}
// Kalle modellen for å fullføre oppdraget
if (!\_board.Complete(taskId))
{
\_view.ShowMessage("Fant ikke oppdraget.");
}
else
{
\_view.ShowMessage($"Oppdrag {taskId} fullført.");
}

Om modelltestene fortsatt besto.
Test summary: total: 4; failed: 0; succeeded: 4; skipped: 0; duration: 1,7s

Hvordan Model, View og Controller samarbeider.
View tar imot informasjon fra brukeren, Controller behandler inputen og sender den videre, Model utfører selve logikken og endrer dataene. Deretter går resultatet tilbake gjennom Controller til View, som viser det til brukeren.

Hvorfor er det viktig at Program.cs oppretter MissionBoard bare én gang før menyløkken starter?
Fordi vi ønsker å beholde de samme oppdragene gjennom hele programmet.

Hvis MissionBoard opprettes på nytt hver gang menyløkken kjører, vil tidligere oppdrag og endringer kunne gå tapt,derfor Program.cs oppretter MissionBoard bare én gang.

Hvorfor bruker vi TryParse før vi kaller MissionBoard.Complete()?

For å sikkre at brukkeren bruke gyldig id fær kallet Com(id), da bli oppedrag fullført eller ikke (finnes ikke).

Hvorfor skal kontrolleren ikke ,selv lete gjennom listen med oppdrag og endre IsCompleted?

fordi dette er modellens ansvar.

Controller: Tar imot input fra brukeren og sender informasjonen videre til modellen.

Model: Har ansvar for oppdragene, sjekker om oppdraget finnes og endrer IsCompleted,men ikke controllen.

Hvorfor kan modelltestene fortsatt være grønne selv om menyvalg 3 ikke fungerer?

De eksisterende testene kontrollerer modellen, ikke at menyvalgene er riktig koblet til den.

Hva er ansvaret til Model, View og Controller når brukeren fullfører et oppdrag?

1. View (visning)
   Viser menyen til brukeren.

Tar imot ID-en brukeren skriver inn.

Viser resultatet etter at oppdraget er behandlet.

2. Controller (kontroller)
   Leser ID-en fra brukeren.

Gjør teksten om til et heltall ved hjelp av TryParse.

Sender ID-en videre til Model.

Mottar resultatet og sender det tilbake til View.

3. Model (modell)
   Sjekker om oppdraget med den aktuelle ID-en finnes.

Endrer IsCompleted til true dersom oppdraget finnes.

Returnerer resultatet til Controller.
