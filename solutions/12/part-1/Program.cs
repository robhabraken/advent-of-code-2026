var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\12\\input.txt");

var answer = 0;

var mundaneMaps = new Dictionary<char, MundaneMap>();

var inMundane = false;
var currentMundaneMap = new MundaneMap('?');

foreach (var line in input)
{
    if (line.StartsWith("Room"))
        currentMundaneMap = new MundaneMap(line[6]);

    if (line.StartsWith('#') && !inMundane)
        inMundane = true;
    else if (string.IsNullOrWhiteSpace(line))
    {
        if (inMundane)
        {
            currentMundaneMap.Discover();
            mundaneMaps.Add(currentMundaneMap.name, currentMundaneMap);
            inMundane = false;
        }
    }

    if (inMundane)
        currentMundaneMap.map.Add(line);
}

Console.WriteLine(answer);

class MundaneMap(char name)
{
    public static int[,] deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };
    public static int[,] entries = new int[4, 2] { { 0, 9 }, { 9, 18 }, { 18, 9 }, { 9, 0 } };

    public char name = name;
    public List<string> map = [];

    public int[,] stepCount = new int[4, 4];

    public void Discover()
    {
        for (var entry = 0; entry < 4; entry++)
            Traverse([], entry, entries[entry, 0], entries[entry, 1]);
    }
    
    public void Traverse(List<int> visited, int entry, int y, int x)
    {
        var index = y * map.Count + x;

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

            if (dY >= 0 && dY < map.Count && dX >= 0 && dX < map[0].Length && map[dY][dX].Equals('.'))
                Traverse([.. visited], entry, dY, dX);
        }
    }
}