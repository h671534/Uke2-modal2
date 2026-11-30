using System.Reflection.Metadata.Ecma335;

namespace SpaceAcademy;

public class MissionBoard    // klasse inneholder listen med oppdrag
{
    private List<MissionTask> _tasks = new List<MissionTask>();
    private int _nextId = 1;
    public int Count { get { return _tasks.Count; } }

    public MissionTask Add(string title)  //når den kalles add ett task med nextid og title
    {                                     //hver nye oppdrag får nye id ved å øke en hver gang vil add nextid ++,
        var task = new MissionTask(_nextId, title);

        _nextId++;
        _tasks.Add(task);
        return task;
    }

    public List<MissionTask> GetAll() // indre liste _tasks behold elmnter når fjerne Ytre
    {
        return new List<MissionTask>(_tasks); //copy av _tasks     Assert.Same(expected, actual) til å kontrollere at to referanser peker til nøyaktig samme objekt.
    }

    public bool Complete(int id)     //MissionBoard.Complete() akkurat nå? is completed false


    {
        var task = _tasks.Find(task => task.Id == id);

        if (task == null)
            return false;

        task.Complete();
        return true;

    }



}
