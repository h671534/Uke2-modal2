# Arbeidslogg – Oppdragstavlen: test modellen før menyen

## Før koding

Min forventning og begrunnelse:

## Forsøk

| Handling / testnavn | Forventet | Faktisk | Hva lærte jeg? |
| ------------------- | --------- | ------- | -------------- |

## Etterpå

Hvorfor bør MissionBoard bruke MissionTask.Complete() i stedet for å lage sin egen fullføringsregel?

MissionBoard skal finne oppdraget, mens MissionTask skal håndtere selve fullføringen
vorfor er dette bedre?
MissionTask har ansvaret for oppdraget egenskaper. Den bestemmer hvordan et oppdrag blir fullført, for eksempel ved å sette IsCompleted = true.

MissionBoard har ansvaret for tavlen. Den finner riktig oppdrag ved hjelp av ID og ber oppdraget om å fullføre seg.

Hva beskytter listekopien fra GetAll() mot, og hva beskytter den ikke mot?
Hvis GetAll() returnerer en kopi av listen, kan brukeren endre kopien uten å endre den interne listen i MissionBoard
Den beskytter ikke selve objektene i listen.

Hva er forskjellen mellom å sammenligne verdier med Assert.Equal() og å kontrollere referanseidentitet med Assert.Same()

Assert.Equal() = Er verdiene like.

Assert.Same() = Er det samme objekt.Kontrollerer om begge variablene peker på det samme objektet i minnet

Hvorfor bør hver test opprette sin egen MissionBoard?

det kan ikke fullføre test uten å lage egen object , for å sikre at testene er uavhengige av hverandre.
Hvis en test feiler, vet vi at feilen ikke skyldes data fra en tidligere test.
