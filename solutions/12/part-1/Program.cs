var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\12\\input.txt");

var answer = 0;

var rooms = new Dictionary<char, Room>();

var inRecursive = false;
var inMundane = false;
var currentRoom = new Room('?');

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

    if (inRecursive)
        currentRoom.recursive.Add(line);

    if (inMundane)
        currentRoom.mundane.Add(line);
}
currentRoom.DiscoverMundaneMap();
rooms.Add(currentRoom.name, currentRoom);

foreach (var room in rooms.Values)
    room.BuildRecursiveModeGraph(rooms);

// TODO: recursive expension

// my first recurisve graph know the answers of the base level
// now, I am going to traverse the same 5x5 grid (T), but instead, don't use the mundane map, but the recursiveStepCount to traverse
// then again, to the same, but swap out the recursiveStepCount with the other level

for (var level = 1; level <= 8; level++)
    foreach (var room in rooms.Values)
        room.BuildExpansionGraph(rooms, level);

// i think I need to subtract 1 for the first step of my final answer
// because all other rooms connected strep through to the next room and that's one step
// while the last room on the right ends _in_ the last room, so that's on less than all rooms inbetween
Console.WriteLine(rooms['T'].recursiveStepCount[3, 1, 8] - 1);




class Room(char name)
{
    public static readonly int EntryIndex = 9; // 2 or 9
    public static int[,] DeltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };
    public static int[,] Entries = new int[4, 2] { { 0, EntryIndex }, { EntryIndex, EntryIndex * 2 }, { EntryIndex * 2, EntryIndex }, { EntryIndex, 0 } };

    public char name = name;
    public List<string> recursive = [];
    public List<string> mundane = [];

    public int[,] mundaneStepCount = new int[4, 4];
    public long[,,] recursiveStepCount = new long[4, 4, 9];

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
                    mundaneStepCount[entry, exit] = visited.Count;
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

    public void BuildRecursiveModeGraph(Dictionary<char, Room> allRooms)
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
                        var steps = allRooms[currentRoom].mundaneStepCount[from, dir];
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
                TraverseRecursive([], map[(y, x, 0)], 0);
            else if (x == width - 1 && map[(y, x, 1)].neighbors.Count > 0)
                TraverseRecursive([], map[(y, x, 1)], 0);
            else if (y == height - 1 && map[(y, x, 2)].neighbors.Count > 0)
                TraverseRecursive([], map[(y, x, 2)], 0);
            else if (x == 0 && map[(y, x, 3)].neighbors.Count > 0)
                TraverseRecursive([], map[(y, x, 3)], 0);
        }
    }

    public void TraverseRecursive(List<Node> visited, Node here, long steps)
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

            recursiveStepCount[from, to, 0] = steps;
            return;
        }

        foreach (var neighbor in here.neighbors.Keys)
            TraverseRecursive([.. visited], neighbor, steps + here.neighbors[neighbor]);
    }

    public void BuildExpansionGraph(Dictionary<char, Room> allRooms, int level)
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
                        var steps = allRooms[currentRoom].recursiveStepCount[from, dir, level - 1];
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
                TraverseExpansion([], map[(y, x, 0)], 0, level);
            else if (x == width - 1 && map[(y, x, 1)].neighbors.Count > 0)
                TraverseExpansion([], map[(y, x, 1)], 0, level);
            else if (y == height - 1 && map[(y, x, 2)].neighbors.Count > 0)
                TraverseExpansion([], map[(y, x, 2)], 0, level);
            else if (x == 0 && map[(y, x, 3)].neighbors.Count > 0)
                TraverseExpansion([], map[(y, x, 3)], 0, level);
        }
    }

    public void TraverseExpansion(List<Node> visited, Node here, long steps, int level)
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

            recursiveStepCount[from, to, level] = steps;
            return;
        }

        foreach (var neighbor in here.neighbors.Keys)
            TraverseExpansion([.. visited], neighbor, steps + here.neighbors[neighbor], level);
    }
}

class Node(int y, int x, bool edge)
{
    public int y = y;
    public int x = x;

    public bool edge = edge;

    public Dictionary<Node, long> neighbors = [];
}