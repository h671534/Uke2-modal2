using SpaceAcademy;
using SpaceAcademy.ConsoleApp;

var board = new MissionBoard();  //  opprettes MissionBoard \tavle\

var view = new MissionView(); // opprettes MissionView \visning\

Console.WriteLine("Demo 1: tom tavle");
view.ShowTasks(board.GetAll());

board.Add("Sjekk antenne");                   //legges oppdrag til i tavlen første lage object tavlen og ligge til ny oppdrag som her 
var rover = board.Add("Lad rover");
board.Complete(rover.Id);
Console.WriteLine("Demo 2: to oppdrag");
view.ShowTasks(board.GetAll());             //// sendes oppdragene til ShowTasks() som tar oppdrager som list

Console.WriteLine("Demo 3: vis igjen");

view.ShowTasks(board.GetAll());
Console.WriteLine($"Antall fortsatt: {board.Count}; rover fullført: {rover.IsCompleted}");



//Test summary: total: 4; failed: 0; succeeded: 4; skipped: 0; duration: 4,6s
//
// Er antall oppdrag fortsatt 2? ja
//Er oppdraget «Lad rover» fortsatt fullført? ja
// Vises «Sjekk antenne» fortsatt som Venter? ja
// Inneholder ShowTasks() bare kode som leser informasjon og skriver ut tekst? ja

// Test summary: total: 4; failed: 0; succeeded: 4; skipped: 0; duration: 1,7s
// 
// Hvordan du kontrollerte at visningen ikke endret oppdragene.
//via metode  ShowTasks, at vi får liste av oppdragene vi har.
// 