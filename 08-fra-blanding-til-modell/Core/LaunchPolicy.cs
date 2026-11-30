namespace SpaceAcademy;

public static class LaunchPolicy
{
    public static bool CanLaunch(int fuel, bool safetyApproved) //jed endret return av metode
    {
        return fuel >= 50 && safetyApproved;

    }//

    // if(fuel >= 50 && safetyApproved){
    //     return true;
    // }
    // return false;


}