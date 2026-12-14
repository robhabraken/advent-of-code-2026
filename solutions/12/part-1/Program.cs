var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\12\\input.txt");

var rooms = new Dictionary<char, Room>();

var currentRoom = new Room('?');
var inRecursive = false;
var inMundane = false;
foreach (var line in input)
{
    if (line.StartsWith("Room"))
        currentRoom = new Room(line[6]);
    else if (line.StartsWith('#') && !inMundane)
        inMundane = true;
    else if (string.IsNullOrWhiteSpace(line))
    {
        if (inRecursive)
            inRecursive = false;

        if (inMundane)
        {
            inMundane = false;
            currentRoom.DiscoverMundaneMap();
            rooms.Add(currentRoom.name, currentRoom);
        }
    }
    else if (!inRecursive && !inMundane)
        inRecursive = true;

    if (inRecursive) currentRoom.recursive.Add(line);
    if (inMundane) currentRoom.mundane.Add(line);
}
currentRoom.DiscoverMundaneMap();
rooms.Add(currentRoom.name, currentRoom);

for (var level = 0; level <= 8; level++)
    foreach (var room in rooms.Values)
        room.BuildGraph(rooms, level);

Console.WriteLine(rooms['T'].stepCount[3, 1, 9] - 1); // minus one, because we stop in the last room and don't step past it

class Room(char name)
{
    public static readonly int EntryIndex = 9;
    public static int[,] DeltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };
    public static int[,] Entries = new int[4, 2] { { 0, EntryIndex }, { EntryIndex, EntryIndex * 2 }, { EntryIndex * 2, EntryIndex }, { EntryIndex, 0 } };

    public char name = name;
    public List<string> mundane = [];
    public List<string> recursive = [];

    public long[,,] stepCount = new long[4, 4, 10];

    public void DiscoverMundaneMap()
    {
        for (var entry = 0; entry < 4; entry++)
            TraverseMundane([], entry, Entries[entry, 0], Entries[entry, 1]);
    }
    
    public void TraverseMundane(List<int> visited, int entry, int y, int x)
    {
        var index = y * mundane.Count + x;

        if (visited.Contains(index)) return;

        visited.Add(index);

        if (visited.Count > 1)
            for (var exit = 0; exit < 4; exit++)
                if (Entries[exit, 0] == y && Entries[exit, 1] == x)
                {
                    stepCount[entry, exit, 0] = visited.Count;
                    return;
                }

        for (var dir = 0; dir < 4; dir++)
        {
            var dY = y + DeltaMap[dir, 0];
            var dX = x + DeltaMap[dir, 1];

            if (dY >= 0 && dY < mundane.Count && dX >= 0 && dX < mundane[0].Length && mundane[dY][dX].Equals('.'))
                TraverseMundane([.. visited], entry, dY, dX);
        }
    }

    public void BuildGraph(Dictionary<char, Room> allRooms, int level)
    {
        var height = recursive.Count;
        var width = recursive[0].Length;
        var map = new Dictionary<(int y, int x, int direction), Node>();

        // create nodes, 4 for each tile (per entry/exit)
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                for (var dir = 0; dir < 4; dir++)
                    map.Add((y, x, dir), new Node(y, x,
                        (y == 0 && dir == 0) || (x == width - 1 && dir == 1) || (y == height - 1 && dir == 2) || (x == 0 && dir == 3)));

        // connect neighbords based on if we can reach an exit
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var currentRoom = recursive[y][x];
                for (var dir = 0; dir < 4; dir++)
                {
                    var dY = y + DeltaMap[dir, 0];
                    var dX = x + DeltaMap[dir, 1];

                    for (var from = 0; from < 4; from++)
                    {
                        var steps = allRooms[currentRoom].stepCount[from, dir, level];
                        if (steps > 0)
                        {
                            var fromNode = map[(y, x, from)];
                            if (fromNode != null)
                            {
                                Node? toNode = null;
                                if (dY >= 0 && dY < height && dX >= 0 && dX < width)
                                    toNode = map[(dY, dX, (dir + 2) % 4)]; // reversed direction due to target's perspective
                                else if (dY < 0 && from != 0)
                                    toNode = map[(y, x, 0)];
                                else if (dY == height && from != 2)
                                    toNode = map[(y, x, 2)];
                                else if (dX < 0 && from != 3)
                                    toNode = map[(y, x, 3)];
                                else if (dX == width && from != 1)
                                    toNode = map[(y, x, 1)];

                                if (toNode != null)
                                    fromNode.neighbors.Add(toNode, steps);
                            }
                        }
                    }
                }
            }
        }

        // discover possible routes from one edge to the other
        for (var entry = 0; entry < 4; entry++)
        {
            var y = Entries[entry, 0];
            var x = Entries[entry, 1];

            if (y == 0 && map[(y, x, 0)].neighbors.Count > 0)
                TraverseGraph([], map[(y, x, 0)], 0, level + 1);
            else if (x == width - 1 && map[(y, x, 1)].neighbors.Count > 0)
                TraverseGraph([], map[(y, x, 1)], 0, level + 1);
            else if (y == height - 1 && map[(y, x, 2)].neighbors.Count > 0)
                TraverseGraph([], map[(y, x, 2)], 0, level + 1);
            else if (x == 0 && map[(y, x, 3)].neighbors.Count > 0)
                TraverseGraph([], map[(y, x, 3)], 0, level + 1);
        }
    }

    public void TraverseGraph(List<Node> visited, Node here, long steps, int level)
    {
        if (visited.Contains(here)) return;

        visited.Add(here);

        if (here.edge && !visited[0].Equals(here))
        {
            int from = -1, to = -1;
            for (var entry = 0; entry < 4; entry++)
            {
                var y = Entries[entry, 0];
                var x = Entries[entry, 1];

                if (visited[0].y == y && visited[0].x == x)
                    from = entry;
                else if (here.y == y && here.x == x)
                    to = entry;
            }

            stepCount[from, to, level] = steps;
            return;
        }

        foreach (var neighbor in here.neighbors.Keys)
            TraverseGraph([.. visited], neighbor, steps + here.neighbors[neighbor], level);
    }
}

class Node(int y, int x, bool edge)
{
    public int y = y;
    public int x = x;

    public bool edge = edge;

    public Dictionary<Node, long> neighbors = [];
}