using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Theory]
    [InlineData(50, true, true)] // før endre model den er feilet (forvente er true, actual er false) metode canlunsh gir false
    [InlineData(49, true, false)]

    [InlineData(50, false, false)]
    [InlineData(100, true, true)]   //feil i test , og andre metoder  er bestå. fordi (forvente er true, actual er false) 
    [InlineData(0, true, false)]


    public void CanLaunch_ReturnsAgreedDecision(int fuel, bool approved, bool expected)
    {
        Assert.Equal(expected, LaunchPolicy.CanLaunch(fuel, approved));
    }
}//Test summary: total: 5; failed: 2; succeeded: 3; skipped: 0; duration: 3,8s

// etter endre modell  Test summary: total: 5; failed: 0; succeeded: 5; skipped: 0; duration: 4,2s
//etter endre i program.cs  Test summary: total: 5; failed: 0; succeeded: 5; skipped: 0; duration: 3,0s
//