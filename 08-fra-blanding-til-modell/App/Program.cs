using SpaceAcademy;

Console.Write("Drivstoff (heltall 0–100): ");       ////skriver programmet meldinger til brukeren
int fuel = int.Parse(Console.ReadLine() ?? "0");

Console.Write("Sikkerhet godkjent? Skriv ja: ");
bool approved = Console.ReadLine() == "ja";

// TODO: Bruk LaunchPolicy i stedet for å gjenta regelen her.
//begge må være sann       //leser programmet inn drivstoff og sikkerhetsgodkjenning 

bool canlunch = LaunchPolicy.CanLaunch(fuel, approved); //endret jeg , kall metode her istedet for bool canLaunch = fuel >= 50 && approved;

if (canlunch)
{
    Console.WriteLine("Klar for oppskyting.");    //avgjør programmet om oppskytingen er tillatt
}
else
{
    Console.WriteLine("Oppskyting avvist.");
}

//(50	,ja)  Klar for oppskyting.  begge er sann
//(49,ja)   Oppskyting avvist.    49 < 50 
//
//(50,nei) Oppskyting avvist.  nei må være je 