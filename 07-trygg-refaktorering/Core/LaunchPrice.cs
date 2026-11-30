using System.Reflection.Metadata;

namespace SpaceAcademy;

public static class LaunchPrice
{

    public static int Calculate(int count, bool priority)
    {

        int pris = 0;                 //(count: 1, priority: True, expected: 120) 
        if (priority)
        {
            pris = (count * 100) + (count * 20);  // oppdager feil ved endre 20 


        }
        else
        {

            pris = count * 100;

        }
        return pris;














        // int pris = 0;
        // if (priority)
        // {

        //     if(count >= 0 && count <= 20)
        //     {
        //         pris = count * 100; 

        //     }

        //     x = x + count * 20;
        // }
        // else
        // {
        //     x = count * 100;
        // }
        // return x;
    }
}
