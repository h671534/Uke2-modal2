# Arbeidslogg – Oppskytingspris: forbedre grønn kode

## Før koding

Min forventning og begrunnelse:

## Forsøk

| Handling / testnavn | Forventet | Faktisk | Hva lærte jeg? |
| ------------------- | --------- | ------- | -------------- |

## Etterpå

Før refaktorering Hvor mange tester besto? Alle de fem

ilke navn endret du, og hvorfor? pris , count , proityr gir bedre informasjon hva metode,handler om.
Hvilken gjentakelse eller unødvendig kode fjernet du? bergeing av pris når den er true,samlet de i ett.

Hva er forskjellen på å forbedre beregningen og å endre prisregelen?
Den første handler om add eller fjerne noen opperasjoner,uten å endre hva metode gjør,men endre prisreglen (innformere nye data ved behov uavhengig prisregler da får vi nye priser)

Kan en grønn testpakke garantere riktig oppførsel for tilfeller testene ikke undersøker? Hvorfor eller hvorfor ikke?
Nei,Det kan finnes feil i situasjoner som testene ikke dekker.
for exs: det kan gi bestå i test, men funksjonalitet til en metode som gjøre tets på, kan være feile .
vi endre metode som kjører på bassert på testen,men ikke endre test slik at fungere med metode.
