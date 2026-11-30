using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Fact]
    public void Constructor_PreservesDataAndStartsIncomplete()
    {
        var task = new MissionTask(7, "Sjekk antenne");
        Assert.Equal(7, task.Id);
        Assert.Equal("Sjekk antenne", task.Title);

        Assert.False(task.IsCompleted);

        // Test summary: total: 1; failed: 0; succeeded: 1; skipped: 0; duration: 4,7s
        // TODO: Skriv fullføringstesten     før du implementerer Complete.

    }
    [Fact]
    public void Test_funksjonalitetsomIkkeerimplementertEnnå() //endre testen basert på funksjonaliteten mangler av metode complet()
    {
        var task = new MissionTask(4, "Skal feile");

        task.Complete();

        Assert.True(task.IsCompleted);  //"Red"den er feilet fordi forventet True men actual er False,task.Iscomp gir False//vi må endre metode complet() slike at den fungere
                                        //"Green" endre av complet();
                                        // "Refactor" endre ikke, fordi det er enkelre ,siden at vi har IsComplet() 
                                        // To kall med complet,påvirker ikke på testresultat,siden det følger kravet for metode.

    }//summary: total: 2; failed: 0; succeeded: 2; skipped: 0; duration: 3,9s


    [Fact]
    public void TestName()
    {

        var task = new MissionTask(7, "Sjekke anten");

        task.Complete();
        task.Complete();

        Assert.True(task.IsCompleted);
        Assert.Equal(7, task.Id);
        Assert.Equal("Sjekke anten", task.Title);


    } //summary: total: 3; failed: 0; succeeded: 3; skipped: 0; duration: 3,1s









}
