# Arbeidslogg – Lastestabel: LIFO og forventede unntak

## Før koding

Min forventning og begrunnelse:

## Forsøk

| Handling / testnavn | Forventet | Faktisk | Hva lærte jeg? |
| ------------------- | --------- | ------- | -------------- |

## Etterpå

Hvilken verdi må komme ut først dersom stabelen følger LIFO-prinsippet?
Stack(A,B) B er forst

Hvorfor ville det vært feil å endre testen slik at den forventer det utilsiktede unntaket?
Det ville vært feil fordi testen skal kontrollere at programmet oppfører seg slik kravspesifikasjonen sier, ikke tilpasse seg en feil i koden.(Hvis Pop() kaster feil unntakstype, skal vi rette implementasjonen – ikke endre testen slik at den godtar feilen.)

bruker Assert.Throws fordi vi ønsker å kontrollere at en metode kaster et bestemt unntak når noe går galt som Pop.

Assert.Equal sammenligner to verdier(_,_), mens Assert.Throws kontrollerer om en bestemt type unntak blir kastet.som her når blir stabel tom da,kastet en type unntak med Throws.

Hva viser testene med CargoStack<string> og CargoStack<int> om generiske klasser?
Den samme CargoStack<T>-klassen kan håndtere forskjellige datatyper int,string,double,,,, som string og int,da slipper vi å bruke egen class forhvert type int and string.også blier enkelere å jobbe med ulike datatyper når vi må lage ny stabel og teste den.
