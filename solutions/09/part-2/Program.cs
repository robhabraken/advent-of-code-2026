var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\09\\input.txt");

var deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

var map = new Node[input.Length, input[0].Length];
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        map[y, x] = new Node(y, x, input[y][x], isOpen(input[y][x]));

bool[,] discovered;
List<(int y1, int x1, int y2, int x2)> paths;
Queue<(List<int> visited, int y, int x)> traverseQueue;

deduceShapes();
deduceOptions();
discoverPaths();

var tracesUnknown = 1;
while (tracesUnknown > 0)
{
    removeLoops();
    stitchPaths();
    deduceOptions();
    connectEnds();
    stitchPaths();

    tracesUnknown = 0;
    for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[0].Length; x++)
            if (map[y, x].tile.Equals('.'))
                tracesUnknown++;
}

long printTime = 0;
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        printTime += getBasePrintTime(map[y, x].tile) * (1 + y * 1 + x * 1000);

Console.WriteLine(printTime);

void deduceShapes()
{
    var changed = true;
    while (changed)
    {
        changed = false;
        for (var y = 0; y < input.Length; y++)
        {
            for (var x = 0; x < input[0].Length; x++)
            {
                if (map[y, x].tile.Equals('.'))
                {
                    var known = new bool[4];
                    var open = new bool[4];
                    for (var dir = 0; dir < 4; dir++)
                    {
                        var dY = y + deltaMap[dir, 0];
                        var dX = x + deltaMap[dir, 1];
                        var oppositeDirection = (dir + 2) % 4;

                        if (dY < 0 || dY >= map.GetLength(0) || dX < 0 || dX >= map.GetLength(1) ||
                            !map[dY, dX].tile.Equals('.'))
                            known[dir] = true;

                        if (dY < 0 || dY >= map.GetLength(0) || dX < 0 || dX >= map.GetLength(1))
                            open[dir] = false;
                        else
                            open[dir] = map[dY, dX].connections[oppositeDirection];

                        if (dY < 0 || dY >= map.GetLength(0) || dX < 0 || dX >= map.GetLength(1) ||
                            !map[dY, dX].connections[oppositeDirection])
                            map[y, x].connections[dir] = false;
                    }

                    var newTile = getShape(map[y, x].connections);
                    if (newTile.Equals('.'))
                    {
                        if (open[0] && known[0] && open[2] && known[2]) newTile = '|';
                        if (open[1] && known[1] && open[3] && known[3]) newTile = '-';
                        if (open[0] && known[0] && open[1] && known[1]) newTile = 'L';
                        if (open[1] && known[1] && open[2] && known[2]) newTile = 'F';
                        if (open[2] && known[2] && open[3] && known[3]) newTile = '7';
                        if (open[3] && known[3] && open[0] && known[0]) newTile = 'J';

                        if (!open[1] && known[1] && !open[3] && known[3]) newTile = '|';
                        if (!open[0] && known[0] && !open[2] && known[2]) newTile = '-';
                    }

                    if (!newTile.Equals('.'))
                    {
                        map[y, x].tile = newTile;
                        map[y, x].connections = isOpen(newTile);
                        changed = true;
                    }
                }
            }
        }
    }
}

void deduceOptions()
{
    for (var y = 0; y < input.Length; y++)
    {
        for (var x = 0; x < input[0].Length; x++)
        {
            if (map[y, x].tile.Equals('.'))
            {
                var known = new bool[4];
                var open = new bool[4];
                for (var dir = 0; dir < 4; dir++)
                {
                    var dY = y + deltaMap[dir, 0];
                    var dX = x + deltaMap[dir, 1];
                    var oppositeDirection = (dir + 2) % 4;

                    if (dY < 0 || dY >= map.GetLength(0) || dX < 0 || dX >= map.GetLength(1) ||
                        !map[dY, dX].tile.Equals('.'))
                        known[dir] = true;

                    if (dY < 0 || dY >= map.GetLength(0) || dX < 0 || dX >= map.GetLength(1))
                        open[dir] = false;
                    else
                        open[dir] = map[dY, dX].connections[oppositeDirection];
                }

                if ((open[0] && known[0]) || (open[2] && known[2])) map[y, x].options.Add('|');
                if ((open[1] && known[1]) || (open[3] && known[3])) map[y, x].options.Add('-');
                if ((open[0] && known[0]) || (open[1] && known[1])) map[y, x].options.Add('L');
                if ((open[1] && known[1]) || (open[2] && known[2])) map[y, x].options.Add('F');
                if ((open[2] && known[2]) || (open[3] && known[3])) map[y, x].options.Add('7');
                if ((open[3] && known[3]) || (open[0] && known[0])) map[y, x].options.Add('J');

                if (map[y, x].options.Count == 0)
                    map[y, x].options = ['|', '-', 'L', 'F', '7', 'J'];

                if (known[0] && !open[0])
                {
                    map[y, x].options.Remove('|');
                    map[y, x].options.Remove('L');
                    map[y, x].options.Remove('J');
                }
                if (known[1] && !open[1])
                {
                    map[y, x].options.Remove('-');
                    map[y, x].options.Remove('L');
                    map[y, x].options.Remove('F');
                }
                if (known[2] && !open[2])
                {
                    map[y, x].options.Remove('|');
                    map[y, x].options.Remove('F');
                    map[y, x].options.Remove('7');
                }
                if (known[3] && !open[3])
                {
                    map[y, x].options.Remove('-');
                    map[y, x].options.Remove('7');
                    map[y, x].options.Remove('J');
                }
            }
            else
                map[y, x].options = [map[y, x].tile];
        }

    }
}

void discoverPaths()
{
    paths = [];
    discovered = new bool[input.Length, input[0].Length];
    traverseQueue = new Queue<(List<int> visited, int y, int x)>();
    for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[0].Length; x++)
            if (!map[y, x].tile.Equals('.') && !discovered[y, x])
            {
                traversePath([], y, x);

                while (traverseQueue.Count > 0)
                {
                    var (visited, nY, nX) = traverseQueue.Dequeue();
                    traversePath(visited, nY, nX);
                }
            }
}

void traversePath(List<int> visited, int y, int x)
{
    if (map[y, x].tile.Equals('.'))
    {
        var firstY = visited[0] / input[0].Length;
        var firstX = visited[0] % input[0].Length;
        var lastY = visited[^1] / input[0].Length;
        var lastX = visited[^1] % input[0].Length;

        if (paths.Count > 0)
        {
            var previousEnd = paths[^1];
            if (previousEnd.y1 == firstY && previousEnd.x1 == firstX)
            {
                previousEnd.y1 = lastY;
                previousEnd.x1 = lastX;
                paths[^1] = (lastY, lastX, previousEnd.y2, previousEnd.x2);
            }
            else
                paths.Add((firstY, firstX, lastY, lastX));
        }
        else
            paths.Add((firstY, firstX, lastY, lastX));

        return;
    }

    var index = y * input[0].Length + x;

    if (visited.Contains(index)) return;

    var prevY = visited.Count > 0 ? visited[^1] / input.Length : y;
    var prevX = visited.Count > 0 ? visited[^1] % input.Length : x;

    visited.Add(index);
    discovered[y, x] = true;

    if ("|LJ".Contains(map[y, x].tile) && !(prevY < y && prevX == x)) traverseQueue.Enqueue(([.. visited], y - 1, x));
    if ("-LF".Contains(map[y, x].tile) && !(prevY == y && prevX > x)) traverseQueue.Enqueue(([.. visited], y, x + 1));
    if ("|F7".Contains(map[y, x].tile) && !(prevY > y && prevX == x)) traverseQueue.Enqueue(([.. visited], y + 1, x));
    if ("-7J".Contains(map[y, x].tile) && !(prevY == y && prevX < x)) traverseQueue.Enqueue(([.. visited], y, x - 1));
}

bool removeLoops()
{
    var loopFound = false;
    for (var p = 0; p < paths.Count; p++)
    {
        var y1 = paths[p].y1;
        var x1 = paths[p].x1;
        var y2 = paths[p].y2;
        var x2 = paths[p].x2;

        for (var dir1 = 0; dir1 < 4; dir1++)
        {
            if (map[y1, x1].connections[dir1])
            {
                var dY1 = y1 + deltaMap[dir1, 0];
                var dX1 = x1 + deltaMap[dir1, 1];
                var node1Conn1 = map[dY1, dX1];

                if (node1Conn1.options.Count > 1)
                {
                    for (var dir2 = 0; dir2 < 4; dir2++)
                    {
                        if (node1Conn1.connections[dir2])
                        {
                            var dY2 = node1Conn1.y + deltaMap[dir2, 0];
                            var dX2 = node1Conn1.x + deltaMap[dir2, 1];

                            var node1Conn2 = map[dY2, dX2];

                            if (node1Conn2.options.Count > 1)
                            {
                                for (var dir3 = 0; dir3 < 4; dir3++)
                                {
                                    if (node1Conn2.connections[dir3])
                                    {
                                        var dY3 = node1Conn2.y + deltaMap[dir3, 0];
                                        var dX3 = node1Conn2.x + deltaMap[dir3, 1];

                                        var node1Conn3 = map[dY3, dX3];
                                        if (node1Conn3.Equals(map[y2, x2]))
                                        {
                                            // loop detected, remove connection
                                            node1Conn1.connections[dir2] = false;
                                            node1Conn2.connections[(dir2 + 2) % 4] = false;

                                            // remove options
                                            node1Conn1.RemoveOptions();
                                            node1Conn2.RemoveOptions();

                                            // update path endings
                                            if (node1Conn1.options.Count == 1)
                                                paths[p] = (node1Conn1.y, node1Conn1.x, y2, x2);

                                            if (node1Conn2.options.Count == 1)
                                                paths[p] = (paths[p].y1, paths[p].x1, node1Conn2.y, node1Conn2.x);

                                            // signal update and bail out
                                            loopFound = true;
                                            dir3 = dir2 = dir1 = 4;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }                
            }
        }
    }

    return loopFound;
}

void stitchPaths()
{
    var changed = true;
    while (changed)
    {
        changed = false;

        var newPaths = new List<(int y1, int x1, int y2, int x2)>();
        for (var p = 0; p < paths.Count; p++)
        {
            if (paths[p].y1 == -1)
                continue;

            var y1 = paths[p].y1;
            var x1 = paths[p].x1;
            var y2 = paths[p].y2;
            var x2 = paths[p].x2;

            bool changed1 = false, changed2 = false;
            for (var dir1 = 0; dir1 < 4 && !changed1 && !changed2; dir1++)
            {
                if (map[y1, x1].connections[dir1])
                {
                    var dY1 = y1 + deltaMap[dir1, 0];
                    var dX1 = x1 + deltaMap[dir1, 1];

                    for (var p1 = 0; p1 < paths.Count && !changed1; p1++)
                    {
                        if (p != p1)
                        {
                            if (paths[p1].y1 == dY1 && paths[p1].x1 == dX1 && paths[p1].y2 == dY1 && paths[p1].x2 == dX1)
                            {
                                paths[p] = (dY1, dX1, paths[p].y2, paths[p].x2);
                                paths[p1] = (-1, -1, -1, -1);
                                changed1 = true;
                            }
                            else if (paths[p1].y1 == dY1 && paths[p1].x1 == dX1)
                            {
                                paths[p] = (paths[p1].y2, paths[p1].x2, y2, x2);
                                paths[p1] = (-1, -1, -1, -1);
                                changed1 = true;
                            }
                            else if (paths[p1].y2 == dY1 && paths[p1].x2 == dX1)
                            {
                                paths[p] = (paths[p1].y1, paths[p1].x1, y2, x2);
                                paths[p1] = (-1, -1, -1, -1);
                                changed1 = true;
                            }
                        }
                    }
                }

                if (map[y2, x2].connections[dir1])
                {
                    var dY2 = y2 + deltaMap[dir1, 0];
                    var dX2 = x2 + deltaMap[dir1, 1];

                    for (var p2 = 0; p2 < paths.Count && !changed2; p2++)
                    {
                        if (p != p2)
                        {
                            if (paths[p2].y1 == dY2 && paths[p2].x1 == dX2 && paths[p2].y2 == dY2 && paths[p2].x2 == dX2)
                            {
                                paths[p] = (paths[p].y1, paths[p].x1, dY2, dX2);
                                paths[p2] = (-1, -1, -1, -1);
                                changed2 = true;
                            }
                            else if (paths[p2].y1 == dY2 && paths[p2].x1 == dX2)
                            {
                                paths[p] = (y1, x1, paths[p2].y2, paths[p2].x2);
                                paths[p2] = (-1, -1, -1, -1);
                                changed2 = true;
                            }
                            else if (paths[p2].y2 == dY2 && paths[p2].x2 == dX2)
                            {
                                paths[p] = (y1, x1, paths[p2].y1, paths[p2].x1);
                                paths[p2] = (-1, -1, -1, -1);
                                changed2 = true;
                            }
                        }
                    }
                }
            }
            if (changed1 || changed2) changed = true;
        }

        for (var y = 0; y < input.Length; y++)
        {
            for (var x = 0; x < input[0].Length; x++)
            {
                if (map[y, x].tile.Equals('.'))
                {
                    var count = 0;
                    int[] connectedPaths = [-1, -1, -1, -1];
                    for (var dir = 0; dir < 4; dir++)
                    {
                        if (map[y, x].connections[dir])
                        {
                            var dY = y + deltaMap[dir, 0];
                            var dX = x + deltaMap[dir, 1];

                            connectedPaths[dir] = getPath(dY, dX);
                            if (connectedPaths[dir] >= 0)
                                count++;
                        }
                    }

                    if (count == 2)
                    {
                        int path1 = -1, path2 = -1;
                        var connections = new bool[4];
                        for (var dir = 0; dir < 4; dir++)
                            if (connectedPaths[dir] >= 0)
                            {
                                if (path1 < 0)
                                    path1 = connectedPaths[dir];
                                else
                                    path2 = connectedPaths[dir];
                                connections[dir] = true;
                            }

                        newPaths.Add(stitch(y, x, connections, path1, path2));
                        changed = true;
                    }
                }
            }
        }
        while (paths.Remove((-1, -1, -1, -1))) ;
        paths.AddRange(newPaths);
    }
}

(int, int, int, int) stitch(int y, int x, bool[] connections, int path1, int path2)
{
    int y1 = -1, x1 = 0, y2 = 0, x2 = 0;
    for (var dir = 0; dir < 4; dir++)
    {
        var dY = y + deltaMap[dir, 0];
        var dX = x + deltaMap[dir, 1];

        if (map[y, x].connections[dir] && !connections[dir])
        {
            map[dY, dX].connections[(dir + 2) % 4] = false;
        }
        else if (connections[dir])
        {
            if (y1 == -1)
            {
                var (nY, nX) = getOtherCoord(path1, dY, dX);
                y1 = nY;
                x1 = nX;
            }
            else
            {
                var (nY, nX) = getOtherCoord(path2, dY, dX);
                y2 = nY;
                x2 = nX;
            }
        }
    }

    map[y, x].connections = connections;
    map[y, x].tile = getShape(connections);
    map[y, x].options = [map[y, x].tile];

    paths[path1] = (-1, -1, -1, -1);
    paths[path2] = (-1, -1, -1, -1);

    return (y1, x1, y2, x2);
}

void connectEnds()
{
    // turn new single traces into paths
    for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[0].Length; x++)
            if (map[y, x].tile.Equals('.') && map[y, x].options.Count == 1)
            {
                map[y, x].tile = map[y, x].options.First();
                paths.Add((y, x, y, x));
            }

    // repair traces that are known but not yet set
    for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[0].Length; x++)
            if (map[y, x].tile.Equals('.') && map[y, x].options.Count > 1)
            {
                var trace = getShape(map[y, x].connections);
                if (!trace.Equals('.'))
                {
                    map[y, x].tile = trace;
                    map[y, x].options = [trace];
                    paths.Add((y, x, y, x));
                }
            }
}

int getPath(int y, int x)
{
    for (var p = 0; p < paths.Count; p++)
        if ((paths[p].y1 == y && paths[p].x1 == x) || (paths[p].y2 == y && paths[p].x2 == x))
            return p;

    return -1;
}

(int, int) getOtherCoord(int path, int y, int x)
{
    if (paths[path].y1 == y && paths[path].x1 == x)
        return (paths[path].y2, paths[path].x2);
    else
        return (paths[path].y1, paths[path].x1);
}

static bool[] isOpen(char tile) => [".|LJ".Contains(tile), ".-FL".Contains(tile), ".|F7".Contains(tile), ".-7J".Contains(tile)];

static char getShape(bool[] connections)
{
    if (connections[0] && !connections[1] && connections[2] && !connections[3]) return '|';
    if (!connections[0] && connections[1] && !connections[2] && connections[3]) return '-';
    if (connections[0] && connections[1] && !connections[2] && !connections[3]) return 'L';
    if (!connections[0] && connections[1] && connections[2] && !connections[3]) return 'F';
    if (!connections[0] && !connections[1] && connections[2] && connections[3]) return '7';
    if (connections[0] && !connections[1] && !connections[2] && connections[3]) return 'J';
    return '.';
}

static int getBasePrintTime(char trace) => trace switch
{
    '|' => 2,
    '-' => 3,
    'F' => 5,
    '7' => 7,
    'L' => 11,
    'J' => 13,
    _ => 0
};

class Node(int y, int x, char tile, bool[] connections)
{
    public int y = y;
    public int x = x;
    public char tile = tile;
    public bool[] connections = connections;
    public HashSet<char> options = [];

    public void RemoveOptions()
    {
        if (!connections[0])
        {
            options.Remove('|');
            options.Remove('L');
            options.Remove('J');
        }
        if (!connections[1])
        {
            options.Remove('-');
            options.Remove('L');
            options.Remove('F');
        }
        if (!connections[2])
        {
            options.Remove('|');
            options.Remove('F');
            options.Remove('7');
        }
        if (!connections[3])
        {
            options.Remove('-');
            options.Remove('7');
            options.Remove('J');
        }

        if (options.Count == 1)
            tile = options.First();
    }
}