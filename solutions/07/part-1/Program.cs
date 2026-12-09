var lines = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\07\\input.txt");

var answer = string.Empty;
var locations = new Dictionary<string, Location>();

foreach (var line in lines)
{
    var location = new Location(line);
    if (locations.TryGetValue(location.name, out Location? existingLocation))
        existingLocation.Merge(location);
    else
        locations.Add(location.name, location);
}

while (!locations["SHOVEL"].known)
{
    foreach (var location in locations.Values)
    {
        if (!location.known)
        {
            foreach (var instruction in location.instructions)
            {
                if (instruction.StartsWith("between"))
                {
                    var info = instruction.Replace("between ", string.Empty).Split(" and ");
                    if (locations.TryGetValue(info[0], out Location? value1) &&
                        locations.TryGetValue(info[1], out Location? value2) &&
                        value1.known && value2.known)
                    {
                        location.x = (value1.x + value2.x) / 2;
                        location.y = (value1.y + value2.y) / 2;
                        location.known = true;
                    }
                }
                else
                {
                    var info = instruction.Split(" from ");
                    if (locations.TryGetValue(info[1], out Location? value1) && value1.known)
                    {
                        var delta = info[0].Split(',').Select(int.Parse).ToArray();
                        location.x = value1.x + delta[0];
                        location.y = value1.y + delta[1];
                        location.known = true;
                    }
                }
            }
        }

        if (locations["SHOVEL"].known)
        {
            answer = $"{locations["SHOVEL"].x},{locations["SHOVEL"].y}";
            break;
        }
    }
}

Console.WriteLine(answer);

class Location
{
    public string name;
    public List<string> instructions;
    public bool known = false;
    public int x;
    public int y;

    public Location(string instruction)
    {
        var elements = instruction.Split(" is ");
        name = elements[0];
        instructions = [elements[1]];
        ParseInstructions();
    }

    public void Merge(Location other)
    {
        foreach (var instruction in other.instructions)
            instructions.Add(instruction);

        if (!known && other.known)
        {
            x = other.x;
            y = other.y;
            known = true;
        }
    }

    private void ParseInstructions()
    {
        foreach (var instruction in instructions)
        {
            if (instruction.StartsWith("at"))
            {
                var coords = instruction[3..].Split(',').Select(int.Parse).ToArray();
                x = coords[0];
                y = coords[1];
                known = true;
            }
        }
    }
}