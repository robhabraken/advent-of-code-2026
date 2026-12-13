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
            currentRoom.Discover();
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
currentRoom.Discover();
rooms.Add(currentRoom.name, currentRoom);

foreach (var room in rooms.Values)
{
    Console.WriteLine($"Building graph and find routes for room '{room.name}'");
    buildGraph(room);
    Console.WriteLine();
}


// i think I need to subtract 1 for the first step of my final answer
Console.WriteLine(answer - 1);

void buildGraph(Room room)
{
    var height = room.recursive.Count;
    var width = room.recursive[0].Length;
    var map = new Dictionary<(int y, int x, int direction), Node>();

    // create nodes, 4 for each tile (per entry/exit)
    for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            for (var dir = 0; dir < 4; dir++)
                map.Add((y, x, dir), new Node(y, x, 
                    (y == 0 && dir == 0) || (x == width - 1 && dir == 1) || (y == height - 1 && dir == 2) || (x == 0 && dir == 3)));

    // connect neighbords based on 
    for (var y = 0; y < height; y++)
    {
        for (var x = 0; x < width; x++)
        {
            var currentRoom = room.recursive[y][x];
            for (var dir = 0; dir < 4; dir++)
            {
                var dY = y + Room.DeltaMap[dir, 0];
                var dX = x + Room.DeltaMap[dir, 1];

                for (var from = 0; from < 4; from++)
                {
                    var steps = rooms[currentRoom].stepCount[from, dir];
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
    for (var y = 0; y < height; y++)
    {
        for (var x = 0; x < width; x++)
        {
            if (y == 0 && map[(y, x, 0)].neighbors.Count > 0)
                walk([], map[(y, x, 0)], 0);
            else if (x == width - 1 && map[(y, x, 1)].neighbors.Count > 0)
                walk([], map[(y, x, 1)], 0);
            else if (y == height - 1 && map[(y, x, 2)].neighbors.Count > 0)
                walk([], map[(y, x, 2)], 0);
            else if (x == 0 && map[(y, x, 3)].neighbors.Count > 0)
                walk([], map[(y, x, 3)], 0);
        }
    }
}

void walk(List<Node> visited, Node here, long steps)
{
    if (visited.Contains(here)) return;

    visited.Add(here);

    if (here.edge && !visited[0].Equals(here))
    {
        Console.WriteLine ($"Started at {visited[0].y},{visited[0].x} and reached {here.y},{here.x} in {steps} steps");
        return;
    }

    foreach (var neighbor in here.neighbors.Keys)
        walk([.. visited], neighbor, steps + here.neighbors[neighbor]);
}

class Room(char name)
{
    public static readonly int EntryIndex = 9; // 2 or 9
    public static int[,] DeltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };
    public static int[,] Entries = new int[4, 2] { { 0, EntryIndex }, { EntryIndex, EntryIndex * 2 }, { EntryIndex * 2, EntryIndex }, { EntryIndex, 0 } };

    public char name = name;
    public List<string> recursive = [];
    public List<string> mundane = [];

    public int[,] stepCount = new int[4, 4];

    public void Discover()
    {
        for (var entry = 0; entry < 4; entry++)
            Traverse([], entry, Entries[entry, 0], Entries[entry, 1]);
    }
    
    public void Traverse(List<int> visited, int entry, int y, int x)
    {
        var index = y * mundane.Count + x;

        if (visited.Contains(index)) return;

        visited.Add(index);

        if (visited.Count > 1)
            for (var exit = 0; exit < 4; exit++)
                if (Entries[exit, 0] == y && Entries[exit, 1] == x)
                {
                    stepCount[entry, exit] = visited.Count;
                    return;
                }

        for (var dir = 0; dir < 4; dir++)
        {
            var dY = y + DeltaMap[dir, 0];
            var dX = x + DeltaMap[dir, 1];

            if (dY >= 0 && dY < mundane.Count && dX >= 0 && dX < mundane[0].Length && mundane[dY][dX].Equals('.'))
                Traverse([.. visited], entry, dY, dX);
        }
    }
}

class Node(int y, int x, bool edge)
{
    public int y = y;
    public int x = x;

    public bool edge = edge;

    //public int? minCostToStart;
    //public bool visited;
    //public Node nearestToStart;

    public Dictionary<Node, int> neighbors = [];
}