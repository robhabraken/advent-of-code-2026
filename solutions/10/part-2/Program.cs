var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\10\\input.txt");

int[,] deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

var answer = 1L;
Queue<(int index, int up, int right, int down, int left)> stepQueue;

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
        distances = new (int, int, int, int)[areaCount, areaWidth * regionMap.Count]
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
            region.distances[a, i] = (-1, 0, 0, 0);

        stepQueue = [];
        stepQueue.Enqueue((region.shelterIndexes[a], 0, 0, 0, 0));
        var visited = new List<int>();
        while (stepQueue.Count > 0)
        {
            var (index, up, right, down, left) = stepQueue.Dequeue();
            setDistances(region, a, visited, index, up, right, down, left);
        }
    }

    answer *= region.Search();
    regionMap = [];
}

void setDistances(Region region, int area, List<int> visited, int currentIndex, int up, int right, int down, int left)
{
    visited.Add(currentIndex);
    region.distances[area, currentIndex] = (up, right, down, left);

    for (var dir = 0; dir < 4; dir++)
    {
        var previousIndex = region.steps[area, currentIndex, dir];
        if (previousIndex != currentIndex && !visited.Contains(previousIndex))
            stepQueue.Enqueue((previousIndex, dir == 0 ? up + 1 : up, dir == 1 ? right + 1 : right,
                                              dir == 2 ? down + 1 : down, dir == 3 ? left + 1 : left));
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
    public (int, int, int, int)[,] distances;

    public int Search()
    {
        var h0 = Heuristic(robotIndexes);
        var startKey = Encode(robotIndexes);

        var gScore = new Dictionary<(long, long), int>();
        var queue = new PriorityQueue<(int g, int[] state), int>();

        gScore.Add(startKey, 0);
        queue.Enqueue((0, robotIndexes), h0);

        var nextPos = new int[areaCount];

        while (queue.Count > 0)
        {
            var (g, state) = queue.Dequeue();

            if (Equals(state, shelterIndexes))
                return g;

            if (g > gScore[Encode(state)])
                continue;

            for (var dir = 0; dir < 4; dir++)
            {
                var changed = false;
                for (var a = 0; a < areaCount; a++)
                {
                    var stepTo = steps[a, state[a], dir];
                    nextPos[a] = stepTo;

                    if (stepTo != state[a])
                        changed = true;
                }

                if (!changed) continue;

                var nh = Heuristic(nextPos);
                if (nh == int.MaxValue) continue;

                var ng = g + 1;
                var nextKey = Encode(nextPos);

                if (!gScore.ContainsKey(nextKey) || ng < gScore[nextKey])
                {
                    gScore[nextKey] = ng;
                    queue.Enqueue((ng, [.. nextPos]), ng + nh);
                }
            }
        }

        return int.MaxValue;
    }

    public int Heuristic(int[] positions)
    {
        int distUp = 0, distRight = 0, distDown = 0, distLeft = 0;
        for (var a = 0; a < areaCount; a++)
        {
            var (up, right, down, left) = distances[a, positions[a]];
            if (up == -1)
                return int.MaxValue;
            else
            {
                if (up > distUp) distUp = up;
                if (right > distRight) distRight = right;
                if (down > distDown) distDown = down;
                if (left > distLeft) distLeft = left;
            }
        }
        return distUp + distRight + distDown + distLeft;
    }

    public static (long, long) Encode(int[] values)
    {
        long key1 = 0, key2 = 0;
        for (var i = 0; i < values.Length; i++)
            if (i < 6)
                key1 += (long)values[i] << (i * 12);
            else
                key2 += (long)values[i] << ((i - 6) * 12);

        return (key1, key2);
    }

    public static bool Equals(int[] a, int[] b)
    {
        for (var i = 0; i < a.Length; i++)
            if (a[i] != b[i])
                return false;
        return true;
    }
}