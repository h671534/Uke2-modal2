using Xunit;
using SpaceAcademy;

namespace SpaceAcademy.Tests;

public class ExerciseTests
{
    [Fact]
    public void Pop_EmptyStack_ThrowsInvalidOperationException() //Én av de ferdige testene skal feile med text Stabel er tom
    {
        var stack = new CargoStack<string>();  // laget i ACt case

        // stack.Pop();


        Assert.Equal(0, stack.Count);
        Assert.Throws<InvalidOperationException>(() => stack.Pop());      // Type unntak er:  throw new InvalidOperationException
                                                                          //Unntak forventer testen at stack er tom ,da kaste  throw new InvalidOperationException(

    }//Test summary: total: 1; failed: 0; succeeded: 1; skipped: 0; duration: 4,2s
     // TODO: Test LIFO, telling, gjenbruk og en annen type.



    [Fact]
    public void TestNystabel()  // 
    {
        // Given
        var stack = new CargoStack<string>();


        Assert.Equal(0, stack.Count);


        // When

        // Then
    }




    [Fact]
    public void TestNyElemnt_Push()
    {
        // Given
        string m = "A";
        // When
        var stack = new CargoStack<string>();
        stack.Push(m);

        // Then
        Assert.NotNull(stack);
        Assert.Equal(1, stack.Count);
    }

    [Fact]
    public void TestNyElemnt2_Push()
    {
        // Given

        // When
        var stack = new CargoStack<string>();

        stack.Push("A");
        stack.Push("B");

        Assert.NotNull(stack);
        Assert.Equal(2, stack.Count);

    }

    [Fact]
    public void TestFjerneEn_Pop()
    {
        // Given
        var stack = new CargoStack<string>();
        stack.Push("A");
        stack.Push("B");

        stack.Pop();        //return B

        // When
        Assert.NotNull(stack);
        Assert.Equal(1, stack.Count);

        // Assert.Equal("B", stack.Pop());  // pop return B
        // Assert.Equal(1, stack.Count);


        // Then
    }


    [Fact]
    public void TestFjerneFrastckTo_Pop()// denne test skal kaste et type feil unntak,fordi en stabel skal være tom
    {
        // Given
        var stack = new CargoStack<string>();

        stack.Push("A");

        stack.Pop();
        // When

        Assert.NotNull(stack);
        Assert.Equal(0, stack.Count);

        // Assert.Equal("A", stack.Pop());

        Assert.Throws<InvalidOperationException>(() => stack.Pop());  //kaster feil type unntak InvalidOperationException
        Assert.Equal(0, stack.Count);


        // Then
    }//Test summary: total: 5; failed: 0; succeeded: 5; skipped: 0; duration: 3,5s uten test Ny stabel

    [Fact]
    public void TestCargoStackstring()
    {
        var stack = new CargoStack<string>();

        stack.Push("A");
        stack.Push("B");




        Assert.Equal("B", stack.Pop());
        Assert.Equal(1, stack.Count);




        Assert.Equal("A", stack.Pop());
        Assert.Equal(0, stack.Count);

        Assert.Throws<InvalidOperationException>(() => stack.Pop()); // kan vi bruke stabel igjen når er tom ,og gjøre tester.


    }








    [Fact]
    public void TestCargoStack_IntStack()
    {
        // Given
        var stack = new CargoStack<int>();

        stack.Push(7);



        Assert.Equal(7, stack.Pop());
        Assert.Equal(0, stack.Count);
        // When

        // Then
    }

    [Fact]
    public void TestTomstabeloggjenbruk()
    {
        // Given

        var stack = new CargoStack<string>();

        stack.Push("A");
        stack.Pop();

        Assert.Equal(0, stack.Count);

        stack.Push("C");

        Assert.Equal("C", stack.Pop());

        Assert.Equal(0, stack.Count);


        // When

        // Then
    }

    //Test summary: total: 9; failed: 0; succeeded: 9; skipped: 0; duration: 3,6s  





}



//dotnet test 05-unntak-og-generics/Tests/Tests.csproj