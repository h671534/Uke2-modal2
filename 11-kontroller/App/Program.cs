using SpaceAcademy;
using SpaceAcademy.ConsoleApp;

var board = new MissionBoard(); //  opprettes MissionBoard \tavle\
var view = new MissionView(); // opprettes MissionView \visning\


var controller = new MissionController(board, view); // kobles sammen MissionBoard og MissionView (MV => Controller))
controller.Run();  // kjører kontrolleren, som viser menyen og leser input fra brukeren, og endrer tavlen etter brukerens valg
