namespace SpaceAcademy;

public class MissionTask      //har egenskaper med id og title med metode som sier at den complet eller ikke(T or F)
{
    public int Id { get; }
    public string Title { get; }
    public bool IsCompleted { get; private set; }

    public MissionTask(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public void Complete()
    {
        if (Id != 0 && Title != null)
        {
            IsCompleted = true;
        }

        // TODO: Implementer først etter en rød test.
    }
}
