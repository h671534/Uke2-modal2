# Arbeidslogg – Visningen: vis data uten å endre dem

## Før koding

Min forventning og begrunnelse:

## Forsøk

| Handling / testnavn | Forventet | Faktisk | Hva lærte jeg? |
| ------------------- | --------- | ------- | -------------- |

## Etterpå

Hvorfor består modelltestene selv om visningen ikke er ferdig?
Modelltestene kontrollerer at MissionBoard og MissionTask fungerer riktig. De er ikke avhengige av at ShowTasks() er ferdig implementert.

Hvorfor kan alle modelltestene bestå selv om konsollvisningen er feil?
Modelltestene kan bestå fordi modellen fungerer som den skal, selv om konsollvisningen har feil som en metode som ikke fullføre ennå. Derfor bør vi teste både modellen og visningen separat.

Hvorfor skal ShowTasks() bare lese oppdragenes tilstand og ikke endre den?
Fordi vi skal bare en liste av oppdagene,men ikke endre noen av dem.

Hvorfor får ShowTasks() en liste som argument, i stedet for å opprette sin egen MissionBoard?
med ShowTasks() en liste som argument da vi får liste av oppdragene,da slipper vi ikke å lage egen object esx:
var bord = new MissionBord();
