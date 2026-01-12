namespace LabyrintheExam;

public class Maze
{
    public int[][] Distances { get; init; }
    public bool[][] Grid { get; init; }
    public Queue<(int x, int y, int distance)> ToVisit { get; init; }
    public (int x, int y) Start { get; init; }
    public (int x, int y) Exit { get; init; }

    public Maze(string maze)
    {
        var lines = maze.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int height = lines.Length;
        int width = lines.Max(l => l.Length);

        Grid = new bool[height][];
        Distances = new int[height][];

        for (int i = 0; i < height; i++)
        {
            Grid[i] = new bool[width];
            Distances[i] = new int[width];

            for (int j = 0; j < width; j++)
            {
                if (j < lines[i].Length)
                {
                    char cell = lines[i][j];
                    switch (cell)
                    {
                        case 'D':
                            Start = (i, j);
                            Grid[i][j] = true;
                            break;
                        case 'S':
                            Exit = (i, j);
                            Grid[i][j] = true;
                            break;
                        case '#':
                            Grid[i][j] = false;
                            break;
                        case '.':
                            Grid[i][j] = true;
                            break;
                        default:
                            Grid[i][j] = false;
                            break;
                    }
                }
                else
                {
                    Grid[i][j] = false;
                }
                Distances[i][j] = 0;
            }
        }
        ToVisit = new Queue<(int x, int y, int distance)>();
        ToVisit.Enqueue((Start.x, Start.y, 0));
    }

    public int GetDistance()
    {
        while (!Fill()) {}
        return Distances[Exit.x][Exit.y];
    }

    public IList<(int, int)> GetNeighbours(int x, int y)
    {
        var neighbours = new List<(int, int)>();
        var directions = new[]
        {
            (-1, 0),
            (1, 0),
            (0, -1),
            (0, 1)
        };

        foreach (var (dx, dy) in directions)
        {
            int newX = x + dx;
            int newY = y + dy;

            if (newX < 0 || newX >= Grid.Length || newY < 0 || newY >= Grid[0].Length)
                continue;
            if (newX == Start.x && newY == Start.y)
                continue;
            if (!Grid[newX][newY])
                continue;

            neighbours.Add((newX, newY));
        }
        return neighbours;
    }

    public bool Fill()
    {
        if (ToVisit.Count == 0)
            return false;
        var (x, y, distance) = ToVisit.Dequeue();

        if (x == Exit.x && y == Exit.y)
        {
            Distances[x][y] = distance;
            return true;
        }

        if (Distances[x][y] > 0)
            return false;

        Distances[x][y] = distance;
        var neighbours = GetNeighbours(x, y);

        foreach (var (nx, ny) in neighbours)
        {
            if (Distances[nx][ny] == 0 && (nx != Start.x || ny != Start.y))
            {
                ToVisit.Enqueue((nx, ny, distance + 1));
            }
        }
        return false;
    }

    public IList<(int, int)> GetShortestPath()
    {
        var path = new List<(int, int)>();
        var current = Exit;
        path.Add(current);

        while (current != Start)
        {
            var (x, y) = current;
            var currentDistance = Distances[x][y];

            var directions = new[]
            {
                (-1, 0),
                (1, 0),
                (0, -1),
                (0, 1)
            };

            bool found = false;
            foreach (var (dx, dy) in directions)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx < 0 || nx >= Grid.Length || ny < 0 || ny >= Grid[0].Length)
                    continue;

                if (!Grid[nx][ny])
                    continue;

                if (Distances[nx][ny] == currentDistance - 1)
                {
                    current = (nx, ny);
                    path.Add(current);
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                break;
            }
        }
        path.Reverse();
        return path;
    }
}
