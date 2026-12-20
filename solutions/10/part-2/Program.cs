var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\10\\input.txt");

var answer = 1L;

int[,] deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

var stepQueue = new Queue<(int index, int steps)>();

var regionMap = new List<string>();
foreach (var line in input)
    if (string.IsNullOrWhiteSpace(line))
        parseRegion();
    else
        regionMap.Add(line);
parseRegion();






void parseRegion()
{
    var roomCount = regionMap[1].Split('@').Length - 1;
    var roomWidth = ((regionMap[0].Length - 1) / roomCount) + 1;

    var region = new Region
    {
        roomCount = roomCount,
        roomHeight = regionMap.Count,
        roomWidth = roomWidth,
        steps = new int[roomCount, roomWidth * regionMap.Count, 4],
        robotIndexes = new int[roomCount],
        shelterIndexes = new int[roomCount],
        distances = new int[roomCount, roomWidth * regionMap.Count]
    };

    for (var r = 0; r < roomCount; r++)
    {
        var startX = r * (roomWidth - 1);
        for (var y = 1; y < regionMap.Count - 1; y++)
        {
            for (var x = startX + 1; x < startX + roomWidth - 1; x++)
            {
                var index = y * roomWidth + x - (r * (roomWidth - 1));
                if (!regionMap[y][x].Equals('#')) // only store steps for paths
                {
                    for (var dir = 0; dir < 4; dir++)
                    {
                        var dY = y + deltaMap[dir, 0];
                        var dX = x + deltaMap[dir, 1];

                        if (!regionMap[dY][dX].Equals('#'))
                            region.steps[r, index, dir] = dY * roomWidth + dX - (r * (roomWidth - 1));
                        else
                            region.steps[r, index, dir] = index; // blocked
                    }
                }
                if (regionMap[y][x].Equals('@'))
                    region.robotIndexes[r] = index;
                else if (regionMap[y][x].Equals('S'))
                    region.shelterIndexes[r] = index;
            }
        }

        for (var i = 0; i < roomWidth * region.roomHeight; i++)
            region.distances[r, i] = -1;

        stepQueue = [];
        stepQueue.Enqueue((region.shelterIndexes[r], 0));
        var visited = new List<int>();
        while (stepQueue.Count > 0)
        {
            var (index, steps) = stepQueue.Dequeue();
            setDistances(region, r, visited, index, steps);
        }
    }

    regionMap = [];
}

void setDistances(Region region, int room, List<int> visited, int currentIndex, int steps)
{
    visited.Add(currentIndex);
    region.distances[room, currentIndex] = steps;

    for (var dir = 0; dir < 4; dir++)
    {
        var previousIndex = region.steps[room, currentIndex, dir];
        if (previousIndex != currentIndex && !visited.Contains(previousIndex))
            stepQueue.Enqueue((previousIndex, steps + 1));
    }
}

class Region
{
    public int roomCount;
    public int roomHeight;
    public int roomWidth;
    public int[,,] steps;
    public int[] robotIndexes;
    public int[] shelterIndexes;
    public int[,] distances;
}