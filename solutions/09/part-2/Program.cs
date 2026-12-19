var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\09\\input.txt");

var deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

long printTime = 0;

var map = new char[input.Length, input[0].Length];
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        map[y, x] = input[y][x];

solveKnown();

var options = new HashSet<char>[input.Length, input[0].Length];
prepareOptions();
deduceOptions(map, options);

// connect ends
var connections = new List<(int y1, int x1, int y2, int x2)>();
var discovered = new bool[input.Length, input[0].Length];
var walkSureQueue = new Queue<(List<int> visited, int y, int x)>();
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        if (!map[y, x].Equals('.') && !discovered[y, x])
        {
            walkSurePaths([], y, x);

            while (walkSureQueue.Count > 0)
            {
                var item = walkSureQueue.Dequeue();
                walkSurePaths(item.visited, item.y, item.x);
            }
        }

// build condensed graph
var nodes = new Dictionary<int, Node>();
buildCondensedGraph();

while (removeLoops())
{
    for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[0].Length; x++)
            if (options[y, x].Count == 1)
                map[y, x] = options[y, x].First();

    solveKnown();

    prepareOptions();
    deduceOptions(map, options);

    connections = [];
    discovered = new bool[input.Length, input[0].Length];
    walkSureQueue = new Queue<(List<int> visited, int y, int x)>();
    for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[0].Length; x++)
            if (!map[y, x].Equals('.') && !discovered[y, x])
            {
                walkSurePaths([], y, x);

                while (walkSureQueue.Count > 0)
                {
                    var item = walkSureQueue.Dequeue();
                    walkSurePaths(item.visited, item.y, item.x);
                }
            }

    nodes = [];
    buildCondensedGraph();
}

print(true, false);

Console.WriteLine(printTime);

void print(bool calculatePrintTime, bool transformChars = true)
{
    for (var y = 0; y < input.Length; y++)
    {
        for (var x = 0; x < input[0].Length; x++)
        {
            if (calculatePrintTime)
                printTime += getBasePrintTime(map[y, x]) * (1 + y * 1 + x * 1000);
            //if (map[y, x].Equals('.'))
            //{
            //    var fgc = Console.ForegroundColor;
            //    if (transformChars) Console.ForegroundColor = ConsoleColor.Red;
            //    Console.Write(options[y, x].Count);
            //    Console.ForegroundColor = fgc;
            //}
            //else if (map[y, x].Equals('#'))
            //{
            //    var fgc = Console.ForegroundColor;
            //    if (transformChars) Console.ForegroundColor = ConsoleColor.DarkBlue;
            //    Console.Write(map[y, x]);
            //    Console.ForegroundColor = fgc;
            //}
            //else
            //{

            //    var c = map[y, x];
            //    if (transformChars)
            //    {
            //        switch (map[y, x])
            //        {
            //            case '|': c = '│'; break;
            //            case '-': c = '─'; break;
            //            case '7': c = '┐'; break;
            //            case 'L': c = '└'; break;
            //            case 'J': c = '┘'; break;
            //            case 'F': c = '┌'; break;
            //        }
            //    }

            //    var fgc = Console.ForegroundColor;
            //    var index = y * input.Length + x;
            //    if (!nodes.ContainsKey(index) && transformChars)
            //        Console.ForegroundColor = ConsoleColor.Green;

            //    Console.Write(c);
            //    Console.ForegroundColor = fgc;
            //}
        }
        //Console.WriteLine();
    }
    //Console.WriteLine();
}

bool removeLoops()
{
    var loopFound = false;
    
    // remove options that can't be - loop detection!
    for (var c = 0; c < connections.Count; c++)
    {
        var y1 = connections[c].y1;
        var x1 = connections[c].x1;
        var y2 = connections[c].y2;
        var x2 = connections[c].x2;

        var node1 = nodes[y1 * input.Length + x1];
        var node2 = nodes[y2 * input.Length + x2];

        var node1ConnDir = 0;
        Node? node1ConnNode = null;
        foreach (var (dir1, conn1) in node1.connections)
        {
            if (!conn1.Equals(node2))
            {
                node1ConnDir = dir1;
                node1ConnNode = conn1;
            }
        }

        var node2ConnDir = 0;
        Node? node2ConnNode = null;
        foreach (var (dir2, conn2) in node2.connections)
        {
            if (!conn2.Equals(node1))
            {
                node2ConnDir = dir2;
                node2ConnNode = conn2;
            }
        }

        if (node1ConnNode != null && node2ConnNode != null)
        {
            for (var i = 0; i < node1ConnNode.connections.Count; i++)
            {
                if (node1ConnNode.connections[i].Item2.Equals(node2ConnNode))
                {
                    // loop!
                    loopFound = true;

                    var loopDir1 = node1ConnNode.connections[i].Item1;
                    var char1ToRemove = fromTo((node1ConnDir + 2) % 4, loopDir1);

                    // remove connection and option
                    node1ConnNode.connections.RemoveAt(i);
                    options[node1ConnNode.y, node1ConnNode.x].Remove(char1ToRemove);

                    for (var j = 0; j < node2ConnNode.connections.Count; j++)
                    {
                        if (node2ConnNode.connections[j].Item2.Equals(node1ConnNode))
                        {
                            var loopDir2 = node2ConnNode.connections[j].Item1;
                            var char2ToRemove = fromTo((node2ConnDir + 2) % 4, loopDir2);

                            // remove other connection and option
                            node2ConnNode.connections.RemoveAt(j);
                            options[node2ConnNode.y, node2ConnNode.x].Remove(char2ToRemove);
                        }
                    }

                    // update options and map
                    if (options[node1ConnNode.y, node1ConnNode.x].Count == 1)
                    {
                        connections[c] = (node1ConnNode.y, node1ConnNode.x, y2, x2);
                        map[node1ConnNode.y, node1ConnNode.x] = options[node1ConnNode.y, node1ConnNode.x].First();
                    }
                    if (options[node2ConnNode.y, node2ConnNode.x].Count == 1)
                    {
                        connections[c] = (connections[c].y1, connections[c].x1, node2ConnNode.y, node2ConnNode.x);
                        map[node2ConnNode.y, node2ConnNode.x] = options[node2ConnNode.y, node2ConnNode.x].First();
                    }

                    break;
                }
            }
        }
    }

    return loopFound;
}

char fromTo(int dirA, int dirB)
{
    if ((dirA == 0 && dirB == 2) || (dirA == 2 && dirB == 0)) return '|';
    if ((dirA == 1 && dirB == 3) || (dirA == 3 && dirB == 1)) return '-';
    if ((dirA == 0 && dirB == 1) || (dirA == 1 && dirB == 0)) return 'L';
    if ((dirA == 1 && dirB == 2) || (dirA == 2 && dirB == 1)) return 'F';
    if ((dirA == 2 && dirB == 3) || (dirA == 3 && dirB == 2)) return '7';
    if ((dirA == 3 && dirB == 0) || (dirA == 0 && dirB == 3)) return 'J';
    return 'X';
}

void buildCondensedGraph()
{    
    // build shortcuts
    foreach (var (y1, x1, y2, x2) in connections)
    {
        if (y1 == y2 && x1 == x2)
            nodes.Add(y1 * input.Length + x1, new Node(map[y1, x1], y1, x1));
        else
        {
            var n1 = new Node(map[y1, x1], y1, x1);
            var n2 = new Node(map[y2, x2], y2, x2);

            var index1 = y1 * input.Length + x1;
            var index2 = y2 * input.Length + x2;

            n1.connections.Add((getDirection(y1, x1), n2));
            n2.connections.Add((getDirection(y2, x2), n1));

            nodes.Add(index1, n1);
            nodes.Add(index2, n2);
        }
    }

    // build option nodes
    for (var y = 0; y < input.Length; y++)
        for (var x = 0; x < input[0].Length; x++)
            if (options[y, x].Count > 1)
                nodes.Add(y * input.Length + x, new Node(map[y, x], y, x));

    // build option connections
    for (var y = 0; y < input.Length; y++)
    {
        for (var x = 0; x < input[0].Length; x++)
        {
            if (options[y, x].Count > 1)
            {
                var index = y * input.Length + x;
                var n = nodes[index];

                var up = options[y, x].Contains('|') || options[y, x].Contains('L') || options[y, x].Contains('J');
                var right = options[y, x].Contains('-') || options[y, x].Contains('L') || options[y, x].Contains('F');
                var down = options[y, x].Contains('|') || options[y, x].Contains('F') || options[y, x].Contains('7');
                var left = options[y, x].Contains('-') || options[y, x].Contains('7') || options[y, x].Contains('J');

                var upIndex = index - input.Length;
                var rightIndex = index + 1;
                var downIndex = index + input.Length;
                var leftIndex = index - 1;

                if (up)
                {
                    if (!n.connections.Contains((0, nodes[upIndex]))) n.connections.Add((0, nodes[upIndex]));
                    if (!nodes[upIndex].connections.Contains((2, n))) nodes[upIndex].connections.Add((2, n));
                }
                if (right)
                {
                    if (!n.connections.Contains((1, nodes[rightIndex]))) n.connections.Add((1, nodes[rightIndex]));
                    if (!nodes[rightIndex].connections.Contains((3, n))) nodes[rightIndex].connections.Add((3, n));
                }
                if (down) 
                {
                    if (!n.connections.Contains((2, nodes[downIndex]))) n.connections.Add((2, nodes[downIndex]));
                    if (!nodes[downIndex].connections.Contains((0, n))) nodes[downIndex].connections.Add((0, n));
                }
                if (left)
                {
                    if (!n.connections.Contains((3, nodes[leftIndex]))) n.connections.Add((3, nodes[leftIndex]));
                    if (!nodes[leftIndex].connections.Contains((1, n))) nodes[leftIndex].connections.Add((1, n));
                }
            }
        }
    }
}

int getDirection(int y, int x)
{
    switch (map[y, x])
    {
        case '|':
            if ("|LJ".Contains(map[y + 1, x]))
                return 0;
            else
                return 2;
        case '-':
            if ("-LF".Contains(map[y, x - 1]))
                return 1;
            else
                return 3;
        case 'L':
            if ("-7J".Contains(map[y, x + 1]))
                return 0;
            else
                return 1;
        case 'F':
            if ("|LJ".Contains(map[y + 1, x]))
                return 1;
            else
                return 2;
        case '7':
            if ("|LJ".Contains(map[y + 1, x]))
                return 3;
            else
                return 2;
        case 'J':
            if ("-LF".Contains(map[y, x - 1]))
                return 0;
            else
                return 3;
        default:
            return -1;
    }
}

void walkSurePaths(List<int> visited, int y, int x)
{
    if (map[y, x].Equals('.'))
    {
        var firstY = visited[0] / input.Length;
        var firstX = visited[0] % input.Length;
        var lastY = visited[^1] / input.Length;
        var lastX = visited[^1] % input.Length;

        if (connections.Count > 0)
        {
            var previousEnd = connections[^1];
            if (previousEnd.y1 == firstY && previousEnd.x1 == firstX)
            {
                previousEnd.y1 = lastY;
                previousEnd.x1 = lastX;
                connections[^1] = (lastY, lastX, previousEnd.y2, previousEnd.x2);
            }
            else
                connections.Add((firstY, firstX, lastY, lastX));
        }
        else
            connections.Add((firstY, firstX, lastY, lastX));

        return;
    }

    var index = y * input.Length + x;

    if (visited.Contains(index)) return;

    var prevY = visited.Count > 0 ? visited[^1] / input.Length : y;
    var prevX = visited.Count > 0 ? visited[^1] % input.Length : x;

    visited.Add(index);
    discovered[y, x] = true;

    var cameFromUp = prevY < y && prevX == x;
    var cameFromRight = prevY == y && prevX > x;
    var cameFromDown = prevY > y && prevX == x;
    var cameFromLeft = prevY == y && prevX < x;

    var up = "|LJ".Contains(map[y, x]) && !cameFromUp;
    var right = "-LF".Contains(map[y, x]) && !cameFromRight;
    var down = "|F7".Contains(map[y, x]) && !cameFromDown;
    var left = "-7J".Contains(map[y, x]) && !cameFromLeft;

    if (up)
        walkSureQueue.Enqueue(([.. visited], y - 1, x));
    if (right)
        walkSureQueue.Enqueue(([.. visited], y, x + 1));
    if (down)
        walkSureQueue.Enqueue(([.. visited], y + 1, x));
    if (left)
        walkSureQueue.Enqueue(([.. visited], y, x - 1));
}

void prepareOptions()
{
    options = new HashSet<char>[input.Length, input[0].Length];
    for (var y = 0; y < input.Length; y++)
    {
        for (var x = 0; x < input[0].Length; x++)
        {
            if (map[y, x].Equals('.'))
            {
                var up = getUp(y, x);
                var right = getRight(y, x);
                var down = getDown(y, x);
                var left = getLeft(y, x);

                var upOpen = up.Equals('7') || up.Equals('F') || up.Equals('|');
                var rightOpen = right.Equals('7') || right.Equals('J') || right.Equals('-');
                var downOpen = down.Equals('J') || down.Equals('L') || down.Equals('|');
                var leftOpen = left.Equals('L') || left.Equals('F') || left.Equals('-');

                var upKnown = isUpKnown(y, x);
                var rightKnown = isRightKnown(y, x);
                var downKnown = isDownKnown(y, x);
                var leftKnown = isLeftKnown(y, x);

                options[y, x] = [];
                if (upOpen || downOpen) options[y, x].Add('|');
                if (leftOpen || rightOpen) options[y, x].Add('-');
                if (upOpen || rightOpen) options[y, x].Add('L');
                if (rightOpen || downOpen) options[y, x].Add('F');
                if (downOpen || leftOpen) options[y, x].Add('7');
                if (leftOpen || upOpen) options[y, x].Add('J');

                if (options[y, x].Count == 0)
                    options[y, x] = ['|', '-', 'L', 'F', '7', 'J'];

                if (upKnown && !upOpen)
                {
                    options[y, x].Remove('|');
                    options[y, x].Remove('L');
                    options[y, x].Remove('J');
                }
                if (rightKnown && !rightOpen)
                {
                    options[y, x].Remove('-');
                    options[y, x].Remove('L');
                    options[y, x].Remove('F');
                }
                if (downKnown && !downOpen)
                {
                    options[y, x].Remove('|');
                    options[y, x].Remove('F');
                    options[y, x].Remove('7');
                }
                if (leftKnown && !leftOpen)
                {
                    options[y, x].Remove('-');
                    options[y, x].Remove('7');
                    options[y, x].Remove('J');
                }
            }
            else
                options[y, x] = [map[y, x]];
        }
    }
}

static void deduceOptions(char[,] map, HashSet<char>[,] options)
{
    for (var y = 0; y < map.GetLength(0); y++)
    {
        for (var x = 0; x < map.GetLength(1); x++)
        {
            if (map[y, x].Equals('.') && options[y, x].Count > 1)
            {
                var upAvailable = false;
                if (y > 0)
                    foreach (var option in options[y - 1, x])
                        if (option.Equals('|') || option.Equals('F') || option.Equals('7'))
                            upAvailable = true;

                var rightAvailable = false;
                if (x < map.GetLength(1) - 1)
                    foreach (var option in options[y, x + 1])
                        if (option.Equals('-') || option.Equals('7') || option.Equals('J'))
                            rightAvailable = true;

                var downAvailable = false;
                if (y < map.GetLength(1) - 1)
                    foreach (var option in options[y + 1, x])
                        if (option.Equals('|') || option.Equals('L') || option.Equals('J'))
                            downAvailable = true;

                var leftAvailable = false;
                if (x > 0)
                    foreach (var option in options[y, x - 1])
                        if (option.Equals('-') || option.Equals('L') || option.Equals('F'))
                            leftAvailable = true;

                if (!upAvailable)
                {
                    options[y, x].Remove('|');
                    options[y, x].Remove('L');
                    options[y, x].Remove('J');
                }

                if (!rightAvailable)
                {
                    options[y, x].Remove('-');
                    options[y, x].Remove('L');
                    options[y, x].Remove('F');
                }

                if (!downAvailable)
                {
                    options[y, x].Remove('|');
                    options[y, x].Remove('F');
                    options[y, x].Remove('7');
                }

                if (!leftAvailable)
                {
                    options[y, x].Remove('-');
                    options[y, x].Remove('7');
                    options[y, x].Remove('J');
                }

                if (options[y, x].Count == 1)
                    map[y, x] = options[y, x].First();
            }
        }
    }
}

void solveKnown()
{
    var changed = true;
    while (changed)
    {
        changed = false;
        for (var y = 0; y < input.Length; y++)
        {
            for (var x = 0; x < input[0].Length; x++)
            {
                if (map[y, x].Equals('.'))
                {
                    var obstructions = new bool[4];
                    for (var i = 0; i < 4; i++)
                    {
                        var dY = y + deltaMap[i, 0];
                        var dX = x + deltaMap[i, 1];
                        obstructions[i] = dY < 0 || dY >= input.Length || dX < 0 || dX >= input[0].Length || map[dY, dX].Equals('#') ||
                                            (i == 0 && (map[dY, dX].Equals('L') || map[dY, dX].Equals('J') || map[dY, dX].Equals('-'))) ||
                                            (i == 1 && (map[dY, dX].Equals('F') || map[dY, dX].Equals('L') || map[dY, dX].Equals('|'))) ||
                                            (i == 2 && (map[dY, dX].Equals('F') || map[dY, dX].Equals('7') || map[dY, dX].Equals('-'))) ||
                                            (i == 3 && (map[dY, dX].Equals('7') || map[dY, dX].Equals('J') || map[dY, dX].Equals('|')));
                    }

                    if (obstructions[0] && obstructions[1]) map[y, x] = '7';
                    else if (obstructions[1] && obstructions[2]) map[y, x] = 'J';
                    else if (obstructions[2] && obstructions[3]) map[y, x] = 'L';
                    else if (obstructions[3] && obstructions[0]) map[y, x] = 'F';
                    else
                    {
                        var up = getUp(y, x);
                        var right = getRight(y, x);
                        var down = getDown(y, x);
                        var left = getLeft(y, x);

                        var upOpen = up.Equals('7') || up.Equals('F') || up.Equals('|');
                        var rightOpen = right.Equals('7') || right.Equals('J') || right.Equals('-');
                        var downOpen = down.Equals('J') || down.Equals('L') || down.Equals('|');
                        var leftOpen = left.Equals('L') || left.Equals('F') || left.Equals('-');

                        var upKnown = isUpKnown(y, x);
                        var rightKnown = isRightKnown(y, x);
                        var downKnown = isDownKnown(y, x);
                        var leftKnown = isLeftKnown(y, x);

                        if (upOpen && downOpen) map[y, x] = '|';
                        if (leftOpen && rightOpen) map[y, x] = '-';
                        if (upOpen && rightOpen) map[y, x] = 'L';
                        if (rightOpen && downOpen) map[y, x] = 'F';
                        if (downOpen && leftOpen) map[y, x] = '7';
                        if (leftOpen && upOpen) map[y, x] = 'J';

                        if (!leftOpen && leftKnown && !rightOpen && rightKnown) map[y, x] = '|';
                        if (!upOpen && upKnown && !downOpen && downKnown) map[y, x] = '-';
                    }

                    if (!map[y, x].Equals('.'))
                        changed = true;
                }
            }
        }
    }
}

char getUp(int y, int x) => y < 1 ? '#' : map[y - 1, x];
char getRight(int y, int x) => x >= input[0].Length - 1 ? '#' : map[y, x + 1];
char getDown(int y, int x) => y >= input.Length - 1 ? '#' : map[y + 1, x];
char getLeft(int y, int x) => x < 1 ? '#' : map[y, x - 1];

bool isUpKnown(int y, int x) => y < 1 || !map[y - 1, x].Equals('.');
bool isRightKnown(int y, int x) => x >= input[0].Length - 1 || !map[y, x + 1].Equals('.');
bool isDownKnown(int y, int x) => y >= input.Length - 1 || !map[y + 1, x].Equals('.');
bool isLeftKnown(int y, int x) => x < 1 || !map[y, x - 1].Equals('.');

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

class Node(char c, int y, int x)
{
    public char c = c;
    public int y = y;
    public int x = x;

    public List<(int, Node)> connections = [];
}