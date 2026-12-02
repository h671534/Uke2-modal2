namespace SpaceAcademy;

public class MissionBoard
{
    private List<MissionTask> _tasks = new List<MissionTask>();
    private int _nextId = 1;
    public int Count { get { return _tasks.Count; } }

    public MissionTask Add(string title)
    {
        var task = new MissionTask(_nextId, title); //
        _nextId++; // Increment the ID for the next task
        _tasks.Add(task);
        return task;
    }

    public List<MissionTask> GetAll() // returnerer en kopi av listen med alle oppdragene, men er ikke koblet til ennå
    {
        return new List<MissionTask>(_tasks);
    }

    public bool Complete(int id)
    {
        foreach (var task in _tasks)
        {
            if (task.Id == id)
            {
                task.Complete();
                return true;
            }
        }
        return false; // Return false if no task with the given ID was found
    }

    public List<MissionTask> GetPending()// returnerer en liste med alle oppdrag som ikke er fullført, men er ikke koblet til ennå
    {
        // skal finne oppdragene som ikke er fullført, og legge dem i en ny resultatliste

        var pendingTasks = new List<MissionTask>(); // Create a new list to hold pending tasks
        foreach (var task in _tasks)
        {
            if (!task.IsCompleted) // Check if the task is not completed (ufullført)
            {
                pendingTasks.Add(task);
            }
        }
        return pendingTasks;
    }
}
