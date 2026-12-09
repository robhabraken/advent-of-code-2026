var lines = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\07\\input.txt");

var rules = new List<Rule>();
var columns = new List<string>();

// parse input
foreach (var line in lines)
{
    var parts = line.Split(" is ");
    var location = parts[0];

    var rule = new Rule();
    if (parts[1].StartsWith("at"))
    {
        var coords = parts[1][3..].Split(',').Select(int.Parse).ToArray();

        rule.values.Add(location, 1);
        rule.result[0] = coords[0];
        rule.result[1] = coords[1];

        addLocation(location);
    }
    else if (parts[1].Contains("from"))
    {
        var subparts = parts[1].Split(" from ");
        var coords = subparts[0].Split(',').Select(int.Parse).ToArray();
        var otherLocation = subparts[1];

        rule.values.Add(location, 1);
        rule.values.Add(otherLocation, -1);
        rule.result[0] = coords[0];
        rule.result[1] = coords[1];

        addLocation(location);
        addLocation(otherLocation);
    }
    else if (parts[1].StartsWith("between"))
    {
        var locations = parts[1][8..].Split(" and ");

        rule.values.Add(location, -2);
        rule.values.Add(locations[0], 1);
        rule.values.Add(locations[1], 1);
        rule.result[0] = 0;
        rule.result[1] = 0;

        addLocation(location);
        addLocation(locations[0]);
        addLocation(locations[1]);
    }
    rules.Add(rule);
}

// build table
var table = new double[rules.Count, columns.Count + 2];
for (var i  = 0; i < rules.Count; i++)
{
    foreach (var location in rules[i].values.Keys)
    {
        var index = columns.IndexOf(location);
        table[i, index] = rules[i].values[location];
    }
    table[i, columns.Count] = rules[i].result[0];
    table[i, columns.Count + 1] = rules[i].result[1];
}

// solve
var pivot = 0;
for (var col = 0; col < columns.Count && pivot < rules.Count; col++)
{
    if (Math.Abs(table[pivot, col]) < 1e-9)
        for (var y = pivot; y < rules.Count; y++)
            if (Math.Abs(table[y, col]) > 1e-9)
            {
                swapRows(y, pivot);
                break;
            }

    if (Math.Abs(table[pivot, col]) > 1e-9)
    {
        // scale col pivot to 1
        if (table[pivot, col] != 1)
        {
            var scale = 1 / table[pivot, col];
            for (var x = 0; x < table.GetLength(1); x++)
                table[pivot, x] *= scale;
            table[pivot, col] = 1;
        }

        // combine rows to set other cols to 0
        for (var y = 0; y < table.GetLength(0); y++)
            if (y != pivot && Math.Abs(table[y, col]) > 1e-9)
            {
                var factor = table[y, col];
                for (var x = 0; x < table.GetLength(1); x++)
                    table[y, x] -= table[pivot, x] * factor;
            }

        pivot++;
    }
}

var xIndex = columns.IndexOf("X");
for (var y = 0; y < table.GetLength(0); y++)
    if (table[y, xIndex] == 1)
        Console.WriteLine($"{table[y, columns.Count]},{table[y, columns.Count + 1]}");

void addLocation(string name)
{
    if (!columns.Contains(name))
        columns.Add(name);
}

void swapRows(int from, int to)
{
    for (var x = 0; x < table.GetLength(1); x++)
        (table[from, x], table[to, x]) = (table[to, x], table[from, x]);
}

class Rule
{
    public Dictionary<string, int> values;
    public int[] result;

    public Rule()
    {
        values = [];
        result = new int[2]; 
    }
}