var lines = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\06\\input.txt");

var lights = new Dictionary<int, Light>();

foreach (var line in lines)
{
    var ids = line.Replace('-', ',').Split(',').Select(int.Parse).ToArray();
    foreach (var id in ids)
        if (!lights.ContainsKey(id))
            lights.Add(id, new Light(id));
}

foreach (var line in lines)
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

var pathA = new List<int>();
var previousPath = cornerPaths[0];
for (var i = 1; i <= cornerPaths[0].Count / 2; i++)
{
    pathA = [];
    walkAdjacent(cornerPaths[1][i], previousPath, pathA, 0);
    previousPath = pathA;
}

Console.WriteLine(pathA[pathA.Count / 2]);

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
        if (!visited.Contains(conn.ID) && conn.connections.Count >= 3 && !neighbourPath.Contains(conn.ID))
            foreach (var secondConn in conn.connections)
                if (neighbourPath.Contains(secondConn.ID))
                {
                    walkAdjacent(conn.ID, neighbourPath, visited, steps + 1);
                    break;
                }
 }

class Light
{
    public int ID;
    public HashSet<Light> connections;

    public Light(int ID)
    {
        connections = [];
        this.ID = ID;
    }
}