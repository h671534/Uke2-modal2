using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Fact]
    public void Add_TwoTasks_AssignsIdsAndStoresTitles()
    {
        var board = new MissionBoard();

        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover"); // får id 2 

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);

        Assert.Equal("Sjekk antenne", first.Title);
        Assert.Equal("Lad rover", second.Title);

        Assert.Equal(2, board.Count);

        Assert.False(first.IsCompleted);
        Assert.False(second.IsCompleted);
    }

    [Fact]
    public void Complete_KnownId_CompletesOnlySelectedTask() //før endre den første er feilet fordi metode Complet(Id) return false
    {
        var board = new MissionBoard();                       //MissionBoard.Complete() ennå ikke er implementer
        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");


        bool result = board.Complete(second.Id);
        Assert.True(result);                           // denne feil,fordi (Forventet True, actul false) metode ikke endre ennå

        Assert.False(first.IsCompleted);                 //
        Assert.True(second.IsCompleted);//              Hva returnerer Complete() akkurat nå uten id gir true
        Assert.Equal(2, board.Count);
    }

    [Fact]
    public void Complete_UnknownId_DoesNotChangeTasks()
    {
        var board = new MissionBoard();
        var task = board.Add("Lad rover");

        Assert.False(board.Complete(99));    //Bestå Complet med uskjent verdi fordi Complete(Int id) gir flase (Forventer False, actul Flase)
        Assert.False(task.IsCompleted);
        Assert.Equal(1, board.Count);
    }

    [Fact]
    public void GetAll_ReturnsCollectionCopy()
    {
        var board = new MissionBoard();
        board.Add("Lad rover");
        var copy = board.GetAll();
        copy.Clear();
        Assert.Equal(1, board.Count);

    }//Test summary: total: 4; failed: 1; succeeded: 3; skipped: 0; duration: 5,1s


    [Fact]
    public void Test_nyttMissionBoardobjektERTom()
    {
        var bord = new MissionBoard();

        Assert.Equal(0, bord.Count);
        Assert.Empty(bord.GetAll());



    }

    [Fact]
    public void Test_leggeTilEttOppdrag()  //6  feiler
    {
        // Arrange
        var board = new MissionBoard();

        var mission = board.Add("Testoppdrag");

        // Act
        bool first = board.Complete(mission.Id);
        bool second = board.Complete(mission.Id);

        // Assert
        Assert.True(first);      //gir false complet(id)
        Assert.True(second);

        Assert.True(mission.IsCompleted); //T
        Assert.Equal(1, board.Count);


    }

    [Fact]
    public void Test_TotavlerERuavhengige()
    {
        // Arrange
        var board1 = new MissionBoard();
        var board2 = new MissionBoard();

        var mission1 = board1.Add("Oppdrag 1");

        // Act

        // Assert
        Assert.Equal(1, board1.Count);
        Assert.Equal(0, board2.Count);

        // Act - legg til første oppdrag i tavle 2
        var mission2 = board2.Add("Oppdrag 2");

        // Assert
        Assert.Equal(1, mission2.Id);
        Assert.Equal(1, board2.Count);



    }

    [Fact]
    public void Test_ListekopieninneholderDESAMMEobjektene()
    {

        var tavle = new MissionBoard();

        tavle.Add("Jamah");


        var mission = tavle.GetAll();


        Assert.Single(mission);

        Assert.Same(tavle.GetAll()[0], mission[0]); //med same compare vi ,oppdraget du la til, er det samme objektet som ligger i den returnerte listen.


    } // etter rettet Complete(int id). Test summary: total: 8; failed: 0; succeeded: 8; skipped: 0; duration: 3,9s





}
