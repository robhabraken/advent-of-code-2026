var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\12\\input.example");

var answer = 0;

var maps = new Dictionary<char, Map>();

var inRecursive = false;
var inMundane = false;
var currentMap = new Map('?');

foreach (var line in input)
{
    if (line.StartsWith("Room"))
        currentMap = new Map(line[6]);
    else if (line.StartsWith('#') && !inMundane)
        inMundane = true;
    else if (string.IsNullOrWhiteSpace(line))
    {
        if (inRecursive)
            inRecursive = false;

        if (inMundane)
        {
            inMundane = false;
            currentMap.Discover();
            maps.Add(currentMap.name, currentMap);
        }
    }
    else if (!inRecursive && !inMundane)
        inRecursive = true;

    if (inRecursive)
        currentMap.recursive.Add(line);

    if (inMundane)
        currentMap.mundane.Add(line);
}
currentMap.Discover();
maps.Add(currentMap.name, currentMap);

Console.WriteLine(answer);

class Map(char name)
{
    public static readonly int entryIndex = 2;
    public static int[,] deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };
    public static int[,] entries = new int[4, 2] { { 0, entryIndex }, { entryIndex, entryIndex * 2 }, { entryIndex * 2, entryIndex }, { entryIndex, 0 } };

    public char name = name;
    public List<string> recursive = [];
    public List<string> mundane = [];

    public int[,] stepCount = new int[4, 4];

    public void Discover()
    {
        for (var entry = 0; entry < 4; entry++)
            Traverse([], entry, entries[entry, 0], entries[entry, 1]);
    }
    
    public void Traverse(List<int> visited, int entry, int y, int x)
    {
        var index = y * mundane.Count + x;

        if (visited.Contains(index)) return;

        visited.Add(index);

        if (visited.Count > 1)
            for (var exit = 0; exit < 4; exit++)
                if (entries[exit, 0] == y && entries[exit, 1] == x)
                {
                    stepCount[entry, exit] = visited.Count;
                    return;
                }

        for (var dir = 0; dir < 4; dir++)
        {
            var dY = y + deltaMap[dir, 0];
            var dX = x + deltaMap[dir, 1];

            if (dY >= 0 && dY < mundane.Count && dX >= 0 && dX < mundane[0].Length && mundane[dY][dX].Equals('.'))
                Traverse([.. visited], entry, dY, dX);
        }
    }
}