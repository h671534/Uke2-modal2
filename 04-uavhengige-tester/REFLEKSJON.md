# Arbeidslogg – Lasterom: test tilstand uten testrekkefølge

## Før koding

Min forventning og begrunnelse:

## Forsøk

| Handling / testnavn | Forventet | Faktisk | Hva lærte jeg? |
| ------------------- | --------- | ------- | -------------- |

## Etterpå

Hvorfor må testen for tredje innlegging selv legge inn de to første enhetene?

fordi hver test har egen rom å ligge inn,hvis vi ligger inne tredje uten å legge første og andre blir count 1,
også for å sørge at TryAdd fungere med tredje elemnt,men her added ikke fordi,gir false.

Hvorfor er det viktig å kontrollere både returverdien fra TryAdd og verdien av Count?

Fordi hvis verdien av count er >= 2 da gir flase av TryAdd da kan ikke add.

Hva kan gå galt hvis alle testene deler samme static CargoBay-objekt?

Kan ikke få actual enheter i rom,byter at count kan ikke berginer antall inheter hvis object er samme i aale tster.
