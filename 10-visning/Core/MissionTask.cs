namespace SpaceAcademy;

public class MissionTask     //fyle tavle(bord) fra missionBord med den oppdrag som har (id,title)
{
    public int Id { get; }
    public string Title { get; }
    public bool IsCompleted { get; private set; }

    public MissionTask(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public void Complete() // fullfører oppdraget, setter IsCompleted til true
    {
        IsCompleted = true;
    }
}
