var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\09\\input.txt");

var deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

bool[] discovered;
List<(int trace1, int trace2)> paths;
Queue<(List<int> visited, int current)> traverseQueue;

// build objects
var border = new Trace(-1, -1, -1, '#');
var damagedTraces = new List<int>();
var traceMap = new Trace[input.Length * input[0].Length];
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
    {
        var index = y * input.Length + x;
        traceMap[index] = new Trace(index, y, x, input[y][x]);
        if (traceMap[index].damaged)
            damagedTraces.Add(index);
    }

// connect objects
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        for (var dir = 0; dir < 4; dir++)
        {
            var dY = y + deltaMap[dir, 0];
            var dX = x + deltaMap[dir, 1];

            if (dY < 0 || dY == input.Length || dX < 0 || dX == input[0].Length)
                traceMap[y * input.Length + x].surroundedBy[dir] = border;
            else
                traceMap[y * input.Length + x].surroundedBy[dir] = traceMap[dY * input.Length + dX];
        }

// deduce shapes
var changed = true;
while (changed)
{
    changed = false;
    var unrepairedTraces = new List<int>();
    foreach (var trace in damagedTraces)
        if (traceMap[trace].DeduceShape())
            changed = true;
        else
            unrepairedTraces.Add(trace);
    damagedTraces = unrepairedTraces;
}

// discover paths
discoverPaths();

// start removing loops and repairing traces
while (damagedTraces.Count > 0)
{
    removeLoops();
    repairScatteredTraces();
    stitchPaths();
}

// calculate print time of mainboard in microseconds
long printTime = 0;
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        printTime += traceMap[y * input.Length + x].GetBasePrintTime() * (1 + y * 1 + x * 1000);

Console.WriteLine(printTime);

void discoverPaths()
{
    paths = [];
    discovered = new bool[input.Length * input[0].Length];
    traverseQueue = new Queue<(List<int> visited, int current)>();
    for (var i = 0; i < traceMap.Length; i++)
        if (!traceMap[i].damaged && !discovered[i])
        {
            traversePath([], i);
            while (traverseQueue.Count > 0)
            {
                var (visited, current) = traverseQueue.Dequeue();
                traversePath(visited, current);
            }
        }
}

void traversePath(List<int> visited, int current)
{
    if (traceMap[current].damaged)
    {
        if (paths.Count > 0)
        {
            // join paths discoverd from same originating trace
            var (previousTrace1, previousTrace2) = paths[^1];
            if (previousTrace1.Equals(visited[0]))
                paths[^1] = (visited[^1], previousTrace2);
            else
                paths.Add((visited[0], visited[^1]));
        }
        else
            paths.Add((visited[0], visited[^1]));

        return;
    }

    if (visited.Contains(current)) return;

    var previous = visited.Count > 0 ? visited[^1] : current;

    visited.Add(current);
    discovered[current] = true;

    for (var dir = 0; dir < 4; dir++)
        if (traceMap[current].open[dir] && traceMap[current].surroundedBy[dir].index != previous)
            traverseQueue.Enqueue(([.. visited], traceMap[current].surroundedBy[dir].index));
}

void removeLoops()
{
    for (var p = 0; p < paths.Count; p++)
        for (var dir1 = 0; dir1 < 4; dir1++)
            if (traceMap[paths[p].trace1].open[dir1])
                if (traceMap[paths[p].trace1].surroundedBy[dir1].damaged)
                    for (var dir2 = 0; dir2 < 4; dir2++)
                        if (traceMap[paths[p].trace1].surroundedBy[dir1].open[dir2])
                            if (traceMap[paths[p].trace1].surroundedBy[dir1].surroundedBy[dir2].damaged)
                                for (var dir3 = 0; dir3 < 4; dir3++)
                                    if (traceMap[paths[p].trace1].surroundedBy[dir1].surroundedBy[dir2].open[dir3])
                                        if (traceMap[paths[p].trace1].surroundedBy[dir1].surroundedBy[dir2].surroundedBy[dir3].index == paths[p].trace2)
                                        {
                                            // loop detected if these traces would be connected together
                                            var trace1 = traceMap[paths[p].trace1].surroundedBy[dir1];
                                            var trace2 = traceMap[paths[p].trace1].surroundedBy[dir1].surroundedBy[dir2];

                                            // remove open connection between these traces
                                            trace1.open[dir2] = false;
                                            trace2.open[(dir2 + 2) % 4] = false;

                                            // update shape deduction
                                            trace1.DeduceShape();
                                            trace2.DeduceShape();

                                            // update pathe endings
                                            if (!trace1.damaged)
                                            {
                                                paths[p] = (trace1.index, paths[p].trace2);
                                                damagedTraces.Remove(trace1.index);
                                            }

                                            if (!trace2.damaged)
                                            {
                                                paths[p] = (paths[p].trace1, trace2.index);
                                                damagedTraces.Remove(trace2.index);
                                            }

                                            // bail out
                                            dir3 = dir2 = dir1 = 4;
                                        }
}

void repairScatteredTraces()
{
    var repairedTraces = new List<int>();
    foreach (var trace in damagedTraces)
    {
        if (traceMap[trace].DeduceShape())
        {
            repairedTraces.Add(trace);
            paths.Add((trace, trace));
        }
    }
    foreach (var trace in repairedTraces)
        damagedTraces.Remove(trace);
}

void stitchPaths()
{
    var changed = true;
    while (changed)
    {
        changed = false;

        var newPaths = new List<(int trace1, int trace2)>();
        for (var p = 0; p < paths.Count; p++)
        {
            if (paths[p].trace1 == -1) continue;

            bool changed1 = false, changed2 = false;
            for (var dir1 = 0; dir1 < 4 && !changed1 && !changed2; dir1++)
            {
                if (traceMap[paths[p].trace1].open[dir1])
                {
                    for (var p1 = 0; p1 < paths.Count && !changed1; p1++)
                    {
                        if (p != p1)
                        {
                            var neighbour = traceMap[paths[p].trace1].surroundedBy[dir1].index;
                            if (paths[p1].trace1 == neighbour && paths[p1].trace2 == neighbour)
                            {
                                paths[p] = (neighbour, paths[p].trace2);
                                paths[p1] = (-1, -1);
                                changed1 = true;
                            }
                            else if (paths[p1].trace1 == neighbour)
                            {
                                paths[p] = (paths[p1].trace2, paths[p].trace2);
                                paths[p1] = (-1, -1);
                                changed1 = true;
                            }
                            else if (paths[p1].trace2 == neighbour)
                            {
                                paths[p] = (paths[p1].trace1, paths[p].trace2);
                                paths[p1] = (-1, -1);
                                changed1 = true;
                            }
                        }
                    }
                }

                if (traceMap[paths[p].trace2].open[dir1])
                {
                    for (var p2 = 0; p2 < paths.Count && !changed2; p2++)
                    {
                        if (p != p2)
                        {
                            var neighbour = traceMap[paths[p].trace2].surroundedBy[dir1].index;
                            if (paths[p2].trace1 == neighbour && paths[p2].trace2 == neighbour)
                            {
                                paths[p] = (paths[p].trace1, neighbour);
                                paths[p2] = (-1, -1);
                                changed2 = true;
                            }
                            else if (paths[p2].trace1 == neighbour)
                            {
                                paths[p] = (paths[p].trace1, paths[p2].trace2);
                                paths[p2] = (-1, -1);
                                changed2 = true;
                            }
                            else if (paths[p2].trace2 == neighbour)
                            {
                                paths[p] = (paths[p].trace1, paths[p2].trace1);
                                paths[p2] = (-1, -1);
                                changed2 = true;
                            }
                        }
                    }
                }
            }
            if (changed1 || changed2) changed = true;
        }

        var repairedTraces = new List<int>();
        foreach (var trace in damagedTraces)
        {
            int connectedPath1 = -1, connectedPath2 = -1;
            var openConnections = new bool[4];
            for (var dir = 0; dir < 4; dir++)
                if (traceMap[trace].open[dir])
                    for (var p = 0; p < paths.Count; p++)
                        if (traceMap[trace].surroundedBy[dir].index == paths[p].trace1 ||
                            traceMap[trace].surroundedBy[dir].index == paths[p].trace2)
                        {
                            if (connectedPath1 < 0)
                                connectedPath1 = p;
                            else
                                connectedPath2 = p;
                            openConnections[dir] = true;
                        }

            if (connectedPath1 >= 0 && connectedPath2 >= 0)
            {
                newPaths.Add(stitch(trace, openConnections, connectedPath1, connectedPath2));
                repairedTraces.Add(trace);
                changed = true;
            }
        }
        foreach (var trace in repairedTraces)
            damagedTraces.Remove(trace);

        while (paths.Remove((-1, -1))) ;
        paths.AddRange(newPaths);
    }
}

(int, int) stitch(int trace, bool[] connections, int path1, int path2)
{
    int trace1 = -1, trace2 = -1;
    for (var dir = 0; dir < 4; dir++)
        if (connections[dir])
            if (trace1 == -1)
            {
                if (traceMap[trace].surroundedBy[dir].index == paths[path1].trace1)
                    trace1 = paths[path1].trace2;
                else
                    trace1 = paths[path1].trace1;
            }
            else
            {
                if (traceMap[trace].surroundedBy[dir].index == paths[path2].trace1)
                    trace2 = paths[path2].trace2;
                else
                    trace2 = paths[path2].trace1;
            }

    traceMap[trace].SetShape(Trace.GetShape(connections));

    paths[path1] = (-1, -1);
    paths[path2] = (-1, -1);

    return (trace1, trace2);
}

class Trace(int index, int y, int x, char shape)
{
    public int index = index;
    public int y = y;
    public int x = x;
    public char shape = shape;
    public bool obstruction = shape.Equals('#');
    public bool damaged = shape.Equals('.');

    public Trace[] surroundedBy = new Trace[4];
    public bool[] open = GetOpenStates(shape);

    public bool DeduceShape()
    {
        if (!damaged) return false;

        UpdateOpenStatesBySurroundingTraces();

        var newShape = GetShape(open);
        if (newShape.Equals('.'))
        {
            if (surroundedBy[0].open[2] && !surroundedBy[0].damaged && surroundedBy[2].open[0] && !surroundedBy[2].damaged) newShape = '|';
            if (surroundedBy[1].open[3] && !surroundedBy[1].damaged && surroundedBy[3].open[1] && !surroundedBy[3].damaged) newShape = '-';
            if (surroundedBy[0].open[2] && !surroundedBy[0].damaged && surroundedBy[1].open[3] && !surroundedBy[1].damaged) newShape = 'L';
            if (surroundedBy[1].open[3] && !surroundedBy[1].damaged && surroundedBy[2].open[0] && !surroundedBy[2].damaged) newShape = 'F';
            if (surroundedBy[2].open[0] && !surroundedBy[2].damaged && surroundedBy[3].open[1] && !surroundedBy[3].damaged) newShape = '7';
            if (surroundedBy[3].open[1] && !surroundedBy[3].damaged && surroundedBy[0].open[2] && !surroundedBy[0].damaged) newShape = 'J';

            if (!surroundedBy[1].open[3] && !surroundedBy[1].damaged && !surroundedBy[3].open[1] && !surroundedBy[3].damaged) newShape = '|';
            if (!surroundedBy[0].open[2] && !surroundedBy[0].damaged && !surroundedBy[2].open[0] && !surroundedBy[2].damaged) newShape = '-';
        }

        if (!newShape.Equals('.'))
        {
            SetShape(newShape);
            return true;
        }

        return false;
    }

    public void SetShape(char shape)
    {
        this.shape = shape;
        damaged = false;
        open = GetOpenStates(shape);
        UpdateSurroundingTraces();
    }

    public int GetBasePrintTime() => shape switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0
    };

    private void UpdateOpenStatesBySurroundingTraces()
    {
        for (var dir = 0; dir < 4; dir++)
            if (!surroundedBy[dir].open[(dir + 2) % 4])
                open[dir] = false;
    }

    private void UpdateSurroundingTraces()
    {
        for (var dir = 0; dir < 4; dir++)
            if (!surroundedBy[dir].obstruction)
                surroundedBy[dir].open[(dir + 2) % 4] = open[dir];
    }

    public static bool[] GetOpenStates(char shape) =>
        [".|LJ".Contains(shape), ".-FL".Contains(shape), ".|F7".Contains(shape), ".-7J".Contains(shape)];

    public static char GetShape(bool[] open)
    {
        if (open[0] && !open[1] && open[2] && !open[3]) return '|';
        if (!open[0] && open[1] && !open[2] && open[3]) return '-';
        if (open[0] && open[1] && !open[2] && !open[3]) return 'L';
        if (!open[0] && open[1] && open[2] && !open[3]) return 'F';
        if (!open[0] && !open[1] && open[2] && open[3]) return '7';
        if (open[0] && !open[1] && !open[2] && open[3]) return 'J';
        return '.';
    }
}