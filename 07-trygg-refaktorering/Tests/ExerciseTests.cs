using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Theory]
    [InlineData(0, false, 0)]
    [InlineData(1, false, 100)]
    [InlineData(2, false, 200)]
    [InlineData(1, true, 120)]  //
    [InlineData(2, true, 240)] //

    [InlineData(20, false, 2000)]
    [InlineData(20, true, 2400)] //

    public void Calculate_ReturnsAgreedPrice(int count, bool priority, int expected)
    {
        Assert.Equal(expected, LaunchPrice.Calculate(count, priority));
    }
} //Test summary: total: 5; failed: 0; succeeded: 5; skipped: 0; duration: 4,8s (før endre)
  //når den true fåe extra 20 i pris for hvert person
  //Test summary: total: 7; failed: 0; succeeded: 7; skipped: 0; duration: 3,7s

//    dotnet test 07-trygg-refaktorering/Tests/Tests.csproj

// Test summary: total: 7; failed: 0; succeeded: 7; skipped: 0; duration: 3,8s (etter endre bare navn til variabler i Calculate)

// etter endre av metode innhold får vi Test summary: total: 7; failed: 0; succeeded: 7; skipped: 0; duration: 3,2s
// etter endre i metode til 21, fåe vi feilteste,Alle som har true som priotry får feil , men alle resten som har flase fortsatt bestå i tester,fordi endre imetoden i del når priorityy er True
//Tester som feilet er (count: 1, priority: True, expected: 120) Expected: 120,  Actual:  121 (Ulike verdier)

//Etter rette feile\ Test summary: total: 7; failed: 0; succeeded: 7; skipped: 0; duration: 3,3s


