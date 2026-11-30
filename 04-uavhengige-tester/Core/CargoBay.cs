namespace SpaceAcademy;

public class CargoBay
{
    private List<string> _items = new List<string>();
    public int Count { get { return _items.Count; } }

    public bool TryAdd(string name)
    {
        if (_items.Count >= 2)     //lett endre max 2 > kan add max to. med enhhet >= 2 kan ikke add enn 1 
        {
            return false;
        }
        _items.Add(name);
        return true;
    }
}
