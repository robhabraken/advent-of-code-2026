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

Console.WriteLine(answer);

void parseRegion()
{
    var areaCount = regionMap[1].Split('@').Length - 1;
    var areaWidth = ((regionMap[0].Length - 1) / areaCount) + 1;

    var region = new Region
    {
        areaCount = areaCount,
        areaHeight = regionMap.Count,
        areaWidth = areaWidth,
        areaSize = areaWidth * regionMap.Count,
        steps = new int[areaCount, areaWidth * regionMap.Count, 4],
        robotIndexes = new int[areaCount],
        shelterIndexes = new int[areaCount],
        distances = new int[areaCount, areaWidth * regionMap.Count]
    };

    for (var a = 0; a < areaCount; a++)
    {
        var startX = a * (areaWidth - 1);
        for (var y = 1; y < regionMap.Count - 1; y++)
        {
            for (var x = startX + 1; x < startX + areaWidth - 1; x++)
            {
                var index = y * areaWidth + x - (a * (areaWidth - 1));
                if (!regionMap[y][x].Equals('#')) // only store steps for paths
                {
                    for (var dir = 0; dir < 4; dir++)
                    {
                        var dY = y + deltaMap[dir, 0];
                        var dX = x + deltaMap[dir, 1];

                        if (!regionMap[dY][dX].Equals('#'))
                            region.steps[a, index, dir] = dY * areaWidth + dX - (a * (areaWidth - 1));
                        else
                            region.steps[a, index, dir] = index; // blocked
                    }
                }
                if (regionMap[y][x].Equals('@'))
                    region.robotIndexes[a] = index;
                else if (regionMap[y][x].Equals('S'))
                    region.shelterIndexes[a] = index;
            }
        }

        for (var i = 0; i < region.areaSize; i++)
            region.distances[a, i] = -1;

        stepQueue = [];
        stepQueue.Enqueue((region.shelterIndexes[a], 0));
        var visited = new List<int>();
        while (stepQueue.Count > 0)
        {
            var (index, steps) = stepQueue.Dequeue();
            setDistances(region, a, visited, index, steps);
        }
    }

    var instructionCount = region.Search();
    answer *= instructionCount;
    Console.WriteLine(instructionCount);

    regionMap = [];
}

void setDistances(Region region, int area, List<int> visited, int currentIndex, int steps)
{
    visited.Add(currentIndex);
    region.distances[area, currentIndex] = steps;

    for (var dir = 0; dir < 4; dir++)
    {
        var previousIndex = region.steps[area, currentIndex, dir];
        if (previousIndex != currentIndex && !visited.Contains(previousIndex))
            stepQueue.Enqueue((previousIndex, steps + 1));
    }
}

class Region
{
    public int areaCount;
    public int areaHeight;
    public int areaWidth;
    public int areaSize;
    public int[,,] steps;
    public int[] robotIndexes;
    public int[] shelterIndexes;
    public int[,] distances;



    public int Search()
    {
        var h0 = Heuristic(robotIndexes);

        var startKey = CreateKey(robotIndexes);
        var goalKey = CreateKey(shelterIndexes);

        var gScore = new Dictionary<string, int>();
        var queue = new PriorityQueue<(int g, string key), int>();

        gScore.Add(startKey, 0);
        queue.Enqueue((0, startKey), h0);

        var nextPos = new int[areaCount];

        while (queue.Count > 0)
        {
            var (g, key) = queue.Dequeue();

            if (key.Equals(goalKey))
                return g;

            if (g > gScore[key])
                continue;

            for (var dir = 0; dir < 4; dir++)
            {
                var changed = false;
                for (var a = 0; a < areaCount; a++)
                {
                    var currentPosition = DecodeKey(key);
                    var previousPosition = steps[a, currentPosition[a], dir];
                    nextPos[a] = previousPosition;

                    if (previousPosition != currentPosition[a])
                        changed = true;
                }

                if (!changed) continue;

                var nh = Heuristic(nextPos);
                if (nh == int.MaxValue) continue;

                var ng = g + 1;
                var nextKey = CreateKey(nextPos);

                if (!gScore.ContainsKey(nextKey) || ng < gScore[nextKey])
                {
                    gScore[nextKey] = ng;
                    queue.Enqueue((ng, nextKey), ng + nh);
                }
            }
        }

        return int.MaxValue;
    }

    public int Heuristic(int[] positions)
    {
        var shortest = 0;
        for (var a = 0; a < areaCount; a++)
        {
            var dist = distances[a, positions[a]];
            if (dist == -1)
                return int.MaxValue;
            else if (dist > shortest)
                shortest = dist;
        }
        return shortest;
    }

    public string CreateKey(int[] values) => string.Join(',', values);

    public int[] DecodeKey(string value) => [.. value.Split(',').Select(int.Parse)];
    
    public bool Equals(int[] a, int[] b)
    {
        for (var i = 0; i < a.Length; i++)
            if (a[i] != b[i])
                return false;
        return true;
    }
}