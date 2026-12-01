using SpaceAcademy;

namespace SpaceAcademy.ConsoleApp;

public class MissionView  // visning av oppdragene på tavlen, og leser input fra brukeren
{
    public void ShowMenu()
    {
        Console.WriteLine("1. Legg til | 2. Vis alle | 3. Fullfør | 0. Avslutt");
    }

    public string ReadInput(string prompt)
    {
        Console.Write(prompt);
        // EOF betyr avslutt. ?? velger høyresiden hvis ReadLine returnerer null.
        return Console.ReadLine() ?? "0";
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void ShowTasks(List<MissionTask> tasks)   //får en liste med oppdrager som argument,trenger derfor ikke opprette sin egen MissionBoard eller hente oppdragene selv,som i sista oppgave 09
    {

        if (tasks.Count == 0)
        {
            Console.WriteLine("Ingen oppdrag");
            return;
        }

        foreach (var task in tasks)
        {
            string status = task.IsCompleted ? "Fullført" : "Venter";  //valgte mellom Venter og Fullført.de som har id 1 full,2 venter

            Console.WriteLine($"ID: {task.Id}, Tittel: {task.Title}, Status: {status}");
        }





        // TODO: Vis tommelding eller alle oppdrag. Ikke endre tasks.
    }
}
