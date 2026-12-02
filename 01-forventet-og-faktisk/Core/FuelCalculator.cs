namespace SpaceAcademy;

public static class FuelCalculator
{
    public static int Calculate(int crewCount, int days) //person[0-20]  day[0-30]   Calcu[0-30]
    {

        if (crewCount < 0 || crewCount > 20 || days < 0 || days > 30)
        {
            throw new ArgumentOutOfRangeException("crewCount must be between 0 and 20, and days must be between 0 and 30.");
        }


        return crewCount * days * 2;// 2 liter per person per dag
    }
}
