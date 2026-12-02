using Xunit;
using SpaceAcademy;
using System.IO.Compression;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Fact]
    public void Add_TwoTasks_AssignsIdsAndStoresTitles()
    {
        var board = new MissionBoard();
        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");
        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Equal("Sjekk antenne", first.Title);
        Assert.Equal("Lad rover", second.Title);
        Assert.Equal(2, board.Count);
        Assert.False(first.IsCompleted);
        Assert.False(second.IsCompleted);
    }

    [Fact]
    public void Complete_KnownId_CompletesOnlySelectedTask()
    {
        var board = new MissionBoard();
        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");

        bool result = board.Complete(second.Id);

        Assert.True(result);
        Assert.False(first.IsCompleted);
        Assert.True(second.IsCompleted);
        Assert.Equal(2, board.Count);
    }

    [Fact]
    public void Complete_UnknownId_DoesNotChangeTasks()
    {
        var board = new MissionBoard();
        var task = board.Add("Lad rover");
        Assert.False(board.Complete(99));
        Assert.False(task.IsCompleted);
        Assert.Equal(1, board.Count);
    }

    [Fact]
    public void GetAll_ReturnsCollectionCopy()
    {
        var board = new MissionBoard();
        board.Add("Lad rover");

        var copy = board.GetAll(); // kopien skal ha samme innhold som tavlen, men er ikke koblet til ennå
        copy.Clear();// endrer kopien, men ikke tavlen
        Assert.Equal(1, board.Count);// tavlen skal fortsatt ha ett oppdrag
    }

    [Fact]
    public void GetPending_MixedBoard_ReturnsOnlyIncompleteTask()
    {
        var board = new MissionBoard();
        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");
        board.Complete(first.Id);

        var pending = board.GetPending();// kopien skal ha samme innhold som tavlen, men bare ufullførte oppdrag(får feil i test før vi implementerer filteret(empty liste))
        Assert.Single(pending);
        Assert.Same(second, pending[0]);
        Assert.Equal(2, board.Count);
    }



    [Fact]
    public void TestTomtavle_GetPending()
    {
        var board = new MissionBoard();
        var pending = board.GetPending(); //før endre GetPending() metode ,return tom liste
        Assert.Empty(pending);




    }

    [Fact]
    public void TestAlleUFullfort_GetPending() // den skal feile, fordi vi ikke har implementert filteret i GetPending() ennå
    { //Opprett en tavle med to oppdrag. Ikke fullfør noen av dem
      // Kall GetPending() og sjekk at listen inneholder begge oppdragene

        var board = new MissionBoard();
        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");

        // board.Complete(first.Id);
        // board.Complete(second.Id);

        var pending = board.GetPending();

        Assert.Equal(2, pending.Count);  //(2,0) forventet 2, men fikk 0 fordi GetPending() returnerer en tom liste
        Assert.Contains(first, pending); // forventet at listen inneholder first, men fikk false fordi GetPending() returnerer en tom liste
        Assert.Contains(second, pending);
    }
    [Fact]
    public void TestAlleFullfort_GetPending()
    {



        var board = new MissionBoard();

        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");

        board.Complete(first.Id);
        board.Complete(second.Id);

        var pending = board.GetPending();

        Assert.Empty(pending);  // forventet tom liste, fordi alle oppdragene er fullført
        Assert.Equal(2, board.Count);
    }

    [Fact]

    public void TestRekkefolge_GetPending()
    {
        var board = new MissionBoard();

        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");
        var third = board.Add("Kontroller drivstoff");


        board.Complete(second.Id);

        var pending = board.GetPending();

        Assert.Equal(2, pending.Count); //oppdrag 1 ,3 .
        Assert.Equal(first, pending[0]);
        Assert.Equal(third, pending[1]);

        Assert.Equal(3, board.Count);
    }

    [Fact]
    public void TestSamlingskopi_GetPending()
    {
        var board = new MissionBoard();

        var first = board.Add("Sjekk antenne");
        var second = board.Add("Lad rover");




        var pending = board.GetPending();


        Assert.Equal(2, board.Count);
        Assert.Equal(2, pending.Count); // oppdrag 1 og 3 er fortsatt i tavlen, selv om vi har tømt kopien
        pending.Clear();// endrer kopien, men ikke tavlen
        Assert.Equal(2, board.Count);
        //Et nytt kall til GetPending() fortsatt returnerer begge oppdragene

        var pending2 = board.GetPending();

        Assert.Equal(2, pending2.Count);// oppdrag 1 og 3 er fortsatt i tavlen, selv om vi har tømt kopien



    }

    //Test summary: total: 10; failed: 0; succeeded: 10; skipped: 0; duration: 4,2s








    // TODO: Tom, alle ufullførte, alle fullførte, rekkefølge og samlingskopi.
}
