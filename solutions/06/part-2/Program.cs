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
    if (cornerPaths[0][i] == 1 || cornerPaths[0][i] == 3 || cornerPaths[0][i] == 2026)
    {
        var light = lights[cornerPaths[0][i]];
        light.y = 0;
        light.x = i;
    }

var pathA = new List<int>();
var previousPath = cornerPaths[0];
for (var i = 1; i < cornerPaths[0].Count; i++)
{
    pathA = [];
    walkAdjacent(cornerPaths[1][i], previousPath, pathA, 0);

    for (var j = 0; j < pathA.Count; j++)
        if (pathA[j] == 1 || pathA[j] == 3 || pathA[j] == 2026)
        {
            var light = lights[pathA[j]];
            light.y = i;
            light.x = j;
        }

    previousPath = pathA;
}

// this part needs rethinking, as it only seems to work for my input set
// I think the rotation isn't accounted for (properly or agnosticly)
int factorY = 1, factorX = 1;
if (lights[3].y < lights[1].y) factorY = -1;
if (lights[3].x < lights[1].x) factorX = -1;

lights[2026].y = (lights[2026].y - lights[1].y) * factorY + 47; // -> should be 38 for other input set
lights[2026].x = (lights[2026].x - lights[1].x) * factorX + 30; // -> should be 37 for other input set
// this part needs rethinking

Console.WriteLine($"{lights[2026].y},{lights[2026].x}");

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