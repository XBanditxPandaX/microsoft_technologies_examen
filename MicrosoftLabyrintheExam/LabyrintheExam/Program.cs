using LabyrintheExam;

var mazeString = @"D..#.
##...
.#.#.
...#.
####S";

Console.WriteLine("=== Résolution de labyrinthe ===");
Console.WriteLine();
Console.WriteLine("Labyrinthe:");
Console.WriteLine(mazeString);
Console.WriteLine();

var maze = new Maze(mazeString);

Console.WriteLine($"Départ: ({maze.Start.x}, {maze.Start.y})");
Console.WriteLine($"Sortie: ({maze.Exit.x}, {maze.Exit.y})");
Console.WriteLine();

var distance = maze.GetDistance();
Console.WriteLine($"Distance minimale: {distance}");
Console.WriteLine();

var path = maze.GetShortestPath();
Console.WriteLine("Chemin le plus court:");
foreach (var (x, y) in path)
{
    Console.WriteLine($"  ({x}, {y})");
}
Console.WriteLine();

Console.WriteLine("Labyrinthe avec le chemin marqué (X):");
var lines = mazeString.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
for (int i = 0; i < lines.Length; i++)
{
    for (int j = 0; j < lines[i].Length; j++)
    {
        if (path.Contains((i, j)))
        {
            if (i == maze.Start.x && j == maze.Start.y)
                Console.Write("D");
            else if (i == maze.Exit.x && j == maze.Exit.y)
                Console.Write("S");
            else
                Console.Write("X");
        }
        else
        {
            Console.Write(lines[i][j]);
        }
    }
    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine("***** Finiiiii *****");