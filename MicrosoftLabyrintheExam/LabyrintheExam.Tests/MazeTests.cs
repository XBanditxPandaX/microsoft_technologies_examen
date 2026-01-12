namespace LabyrintheExam.Tests;

public class MazeTests
{
    private const string ExampleMaze = @"D..#.
##...
.#.#.
...#.
####S";

    [Fact]
    public void Maze_ShouldParseStartAndExitCorrectly()
    {
        var maze = new Maze(ExampleMaze);
        Assert.Equal((0, 0), maze.Start);
        Assert.Equal((4, 4), maze.Exit);
    }

    [Fact]
    public void Maze_ShouldParseWallsAndEmptySpacesCorrectly()
    {
        var maze = new Maze(ExampleMaze);
        Assert.True(maze.Grid[0][0]);
        Assert.False(maze.Grid[1][0]);
        Assert.False(maze.Grid[1][1]);
        Assert.True(maze.Grid[1][2]);
        Assert.True(maze.Grid[4][4]);
        Assert.False(maze.Grid[0][3]);
    }

    [Fact]
    public void Maze_DistancesArrayShouldHaveCorrectSizeAndBeInitializedToZero()
    {
        var maze = new Maze(ExampleMaze);
        Assert.Equal(5, maze.Distances.Length); // 5 lignes
        Assert.Equal(5, maze.Distances[0].Length); // 5 colonnes
        for (int i = 0; i < maze.Distances.Length; i++)
        {
            for (int j = 0; j < maze.Distances[i].Length; j++)
            {
                Assert.Equal(0, maze.Distances[i][j]);
            }
        }
    }

    [Fact]
    public void Maze_ShouldInitializeToVisitQueueWithStartPosition()
    {
        var maze = new Maze(ExampleMaze);
        Assert.Single(maze.ToVisit);
        var firstElement = maze.ToVisit.Peek();
        Assert.Equal((0, 0, 0), firstElement);
    }

    [Fact]
    public void GetNeighbours_ShouldReturnFourNeighbours_WhenAllAreAvailable()
    {
        var simpleMaze = @"D....
.....
.....
.....
....S";
        var maze = new Maze(simpleMaze);
        var neighbours = maze.GetNeighbours(2, 2);

        Assert.Equal(4, neighbours.Count);
        Assert.Contains((1, 2), neighbours);
        Assert.Contains((3, 2), neighbours);
        Assert.Contains((2, 1), neighbours);
        Assert.Contains((2, 3), neighbours);
    }

    [Fact]
    public void GetNeighbours_ShouldNotIncludeStartPosition()
    {
        var maze = new Maze(ExampleMaze);
        var neighbours = maze.GetNeighbours(0, 1);
        Assert.DoesNotContain((0, 0), neighbours);
    }

    [Fact]
    public void GetNeighbours_ShouldNotIncludeWallAbove()
    {
        var maze = new Maze(ExampleMaze);
        var neighbours = maze.GetNeighbours(2, 0);
        Assert.DoesNotContain((1, 0), neighbours);
    }

    [Fact]
    public void GetNeighbours_ShouldNotIncludeWallBelow()
    {
        var maze = new Maze(ExampleMaze);
        var neighbours = maze.GetNeighbours(3, 0);
        Assert.DoesNotContain((4, 0), neighbours);
    }

    [Fact]
    public void GetNeighbours_ShouldNotIncludeWallOnLeft()
    {
        var maze = new Maze(ExampleMaze);
        var neighbours = maze.GetNeighbours(0, 4);
        Assert.DoesNotContain((0, 3), neighbours);
    }

    [Fact]
    public void GetNeighbours_ShouldNotIncludeWallOnRight()
    {
        var maze = new Maze(ExampleMaze);
        var neighbours = maze.GetNeighbours(0, 2);
        Assert.DoesNotContain((0, 3), neighbours);
    }

    [Fact]
    public void GetNeighbours_ShouldNotIncludeOutOfBounds()
    {
        var maze = new Maze(ExampleMaze);
        var neighbours = maze.GetNeighbours(0, 0);

        Assert.DoesNotContain(neighbours, n => n.Item1 < 0 || n.Item2 < 0);
        Assert.DoesNotContain(neighbours, n => n.Item1 >= maze.Grid.Length || n.Item2 >= maze.Grid[0].Length);
    }

    // Tests pour Fill
    [Fact]
    public void Fill_ShouldReturnFalse_WhenNotReachedExit()
    {
        var maze = new Maze(ExampleMaze);
        var result = maze.Fill();
        Assert.False(result);
    }

    [Fact]
    public void Fill_ShouldReturnTrue_WhenReachedExit()
    {
        var simpleMaze = @"D.S";
        var maze = new Maze(simpleMaze);
        bool result = false;
        int maxIterations = 10;
        int iterations = 0;
        while (!result && iterations < maxIterations)
        {
            result = maze.Fill();
            iterations++;
        }
        Assert.True(result);
    }

    [Fact]
    public void Fill_ShouldAddNeighboursToQueue_WithIncrementedDistance()
    {
        var maze = new Maze(ExampleMaze);
        var initialCount = maze.ToVisit.Count;
        Assert.Equal(1, initialCount);
        
        maze.Fill();
        Assert.True(maze.ToVisit.Count > 0);
        var allElements = new List<(int x, int y, int distance)>();
        while (maze.ToVisit.Count > 0)
        {
            allElements.Add(maze.ToVisit.Dequeue());
        }
        Assert.All(allElements, item => Assert.Equal(1, item.distance));
    }

    [Fact]
    public void Fill_ShouldIgnoreAlreadyVisitedCells()
    {
        var simpleMaze = @"D....
.....
....S";
        var maze = new Maze(simpleMaze);
        maze.Fill();
        Assert.Equal(0, maze.Distances[0][0]);
        var queueCountAfterFirst = maze.ToVisit.Count;
        maze.ToVisit.Enqueue((0, 0, 5));
        maze.Fill();
        var result = maze.Fill();
        Assert.False(result);
        Assert.Equal(0, maze.Distances[0][0]);
    }

    // Tests pour GetDistance
    [Fact]
    public void GetDistance_ShouldReturnCorrectDistance_ForSimpleMaze()
    {
        var simpleMaze = @"D.S";
        var maze = new Maze(simpleMaze);
        var distance = maze.GetDistance();
        Assert.Equal(2, distance);
    }

    [Fact]
    public void GetDistance_ShouldReturnCorrectDistance_ForComplexMaze()
    {
        var complexMaze = @"D....
.....
....S";
        var maze = new Maze(complexMaze);
        var distance = maze.GetDistance();
        Assert.Equal(6, distance);
    }

    // Tests pour GetShortestPath
    [Fact]
    public void GetShortestPath_ShouldReturnCorrectPath_ForSimpleMaze()
    {
        var simpleMaze = @"D.S";
        var maze = new Maze(simpleMaze);
        maze.GetDistance();
        var path = maze.GetShortestPath();
        Assert.Equal(3, path.Count);
        Assert.Equal((0, 0), path[0]);
        Assert.Equal((0, 1), path[1]);
        Assert.Equal((0, 2), path[2]);
    }

    [Fact]
    public void GetShortestPath_ShouldReturnCorrectPath_ForComplexMaze()
    {
        var complexMaze = @"D....
.....
....S";
        var maze = new Maze(complexMaze);
        var distance = maze.GetDistance();
        var path = maze.GetShortestPath();
        Assert.Equal(7, path.Count);
        Assert.Equal((0, 0), path[0]);
        Assert.Equal((2, 4), path[path.Count - 1]);
        for (int i = 0; i < path.Count - 1; i++)
        {
            var (x1, y1) = path[i];
            var (x2, y2) = path[i + 1];
            var distance_between = Math.Abs(x2 - x1) + Math.Abs(y2 - y1);
            Assert.Equal(1, distance_between);
        }
    }

    [Fact]
    public void GetShortestPath_ShouldReturnCorrectPath_ForExampleMaze()
    {
        var exampleMaze = @"D..#.
##...
.#.#.
...#.
####S";
        var maze = new Maze(exampleMaze);
        var distance = maze.GetDistance();
        var path = maze.GetShortestPath();
        Assert.Equal((0, 0), path[0]);
        Assert.Equal((4, 4), path[path.Count - 1]);
        Assert.Equal(distance + 1, path.Count);
    }
}
