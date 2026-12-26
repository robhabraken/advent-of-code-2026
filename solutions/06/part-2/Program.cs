var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\06\\input.txt");

var lights = new Dictionary<int, Light>();

foreach (var line in input)
{
    var ids = line.Replace('-', ',').Split(',').Select(int.Parse).ToArray();
    foreach (var id in ids)
        if (!lights.ContainsKey(id))
            lights.Add(id, new Light(id));
}

foreach (var line in input)
{
    var ids = line.Replace('-', ',').Split(',').Select(int.Parse).ToArray();
    for (var i = 1; i < ids.Length; i++)
    {
        lights[ids[0]].connections.Add(lights[ids[i]]);
        lights[ids[i]].connections.Add(lights[ids[0]]);
    }
}

var cornerPaths = new List<List<int>>();
foreach (var light in lights.Values)
    if (light.connections.Count == 2)
    {
        walkEdges(light.ID, [], 0);
        break;
    }

for (var i = 0; i < cornerPaths[0].Count; i++)
    if ((cornerPaths[0][i] >= 1 && cornerPaths[0][i] <= 3) || cornerPaths[0][i] == 2026)
    {
        var light = lights[cornerPaths[0][i]];
        light.y = 0;
        light.x = i;
    }

var currentPath = new List<int>();
var previousPath = cornerPaths[0];
for (var i = 1; i < cornerPaths[1].Count; i++)
{
    currentPath = [];
    walkAdjacent(cornerPaths[1][i], previousPath, currentPath, 0);

    for (var j = 0; j < currentPath.Count; j++)
        if ((currentPath[j] >= 1 && currentPath[j] <= 3) || currentPath[j] == 2026)
        {
            var light = lights[currentPath[j]];
            light.y = i;
            light.x = j;
        }

    previousPath = currentPath;
}

// instruction coordinates
(int x, int y) coordinate1 = (47, 30);
(int x, int y) coordinate2 = (29, 59);
(int x, int y) coordinate3 = (56, 35);

// flip axes if grid is rotated
if (Math.Abs(lights[3].x - lights[1].x) != Math.Abs(coordinate3.x - coordinate1.x))
{
    (lights[1].x, lights[1].y) = (lights[1].y, lights[1].x);
    (lights[2].x, lights[2].y) = (lights[2].y, lights[2].x);
    (lights[3].x, lights[3].y) = (lights[3].y, lights[3].x);
    (lights[2026].x, lights[2026].y) = (lights[2026].y, lights[2026].x);
}

// flip polarity of coordinate system if not equal
var xFactor = (lights[3].x - lights[1].x) - (coordinate3.x - coordinate1.x) == 0 ? 1 : -1;
var yFactor = (lights[3].y - lights[1].y) - (coordinate3.y - coordinate1.y) == 0 ? 1 : -1;

// apply transformation on light 2026
var x2026 = coordinate2.x + ((lights[2026].x - lights[2].x) * xFactor);
var y2026 = coordinate2.y + ((lights[2026].y - lights[2].y) * yFactor);

Console.WriteLine($"{x2026},{y2026}");

void walkEdges(int startId, List<int> visited, int steps)
{
    visited.Add(startId);
    foreach (var conn in lights[startId].connections)
    {
        if (!visited.Contains(conn.ID))
        {
            if (conn.connections.Count == 3)
                walkEdges(conn.ID, [.. visited], steps + 1);
            else if (conn.connections.Count == 2)
            {
                visited.Add(conn.ID);
                cornerPaths.Add(visited);
                return;
            }
        }
    }
}

void walkAdjacent(int startId, List<int> neighbourPath, List<int> visited, int steps)
{
    visited.Add(startId);
    foreach (var conn in lights[startId].connections)
        if (!visited.Contains(conn.ID) && !neighbourPath.Contains(conn.ID))
            foreach (var secondConn in conn.connections)
                if (neighbourPath.Contains(secondConn.ID))
                {
                    walkAdjacent(conn.ID, neighbourPath, visited, steps + 1);
                    break;
                }
}

class Light(int ID)
{
    public int ID = ID;
    public HashSet<Light> connections = [];

    public int y;
    public int x;
}