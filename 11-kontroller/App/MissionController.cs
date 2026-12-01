using SpaceAcademy;

namespace SpaceAcademy.ConsoleApp;

public class MissionController // kontrolleren kobler sammen modellen (MissionBoard) og visningen (MissionView), og håndterer brukerens input
{
    private MissionBoard _board;
    private MissionView _view;

    public MissionController(MissionBoard board, MissionView view) // kontrolleren får referanser til modellen og visningen via konstruktøren
    {
        _board = board;
        _view = view;
    }

    public void Run() // kjører kontrolleren, som viser menyen og leser input fra brukeren, og endrer tavlen etter brukerens valg
    {
        bool running = true;
        while (running)
        {
            _view.ShowMenu();
            string choice = _view.ReadInput("Valg: "); // leser input fra brukeren via visningen

            switch (choice)
            {
                case "1":
                    AddTask(); // legger til et nytt oppdrag med gitt tittel, men er ikke koblet til ennå
                    break;
                case "2":
                    _view.ShowTasks(_board.GetAll()); // viser alle oppdragene på tavlen, men er ikke koblet til ennå
                    break;
                case "3":
                    CompleteTask(); // fullfører oppdraget med gitt id, men er ikke koblet til ennå
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    _view.ShowMessage("Ukjent menyvalg.");
                    break;
            }
        }
    }

    private void AddTask() // legger til et nytt oppdrag med gitt tittel, men er ikke koblet til ennå
    {
        string title = _view.ReadInput("Tittel: ");
        if (string.IsNullOrWhiteSpace(title))
        {
            _view.ShowMessage("Tittel kan ikke være tom.");
            return;
        }
        var task = _board.Add(title); // opprettet nytt oppdrag i tavlen, og får tilbake referanse til det nye oppdraget
        _view.ShowMessage($"Opprettet oppdrag {task.Id}."); // viser melding om at oppdraget ble opprettet, med id-en til det nye oppdraget
    }

    private void CompleteTask() // fullfører oppdraget med gitt id, men er ikke koblet til ennå
    {
        string id = _view.ReadInput("ID: ");
        // Tolke tekst til heltall
        //Hvis teksten er et heltall, kalle _board.Complete(id)


        if (!int.TryParse(id, out int taskId))
        {
            _view.ShowMessage("ID må være et heltall.");
            return;
        }
        // Kalle modellen for å fullføre oppdraget
        if (!_board.Complete(taskId))
        {
            _view.ShowMessage("Fant ikke oppdraget.");
        }
        else
        {
            _view.ShowMessage($"Oppdrag {taskId} fullført.");
        }
    }


}

// Test summary: total: 4; failed: 0; succeeded: 4; skipped: 0; duration: 1,7s
