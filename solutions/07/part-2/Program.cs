var lines = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\07\\input.txt");

var rules = new List<Rule>();
var columnIndex = new Dictionary<string, int>();
var table = new double[rules.Count][];

// parse input
foreach (var line in lines)
{
    var parts = line.Split(" is ");
    var location = parts[0];

    var rule = new Rule();
    if (parts[1].StartsWith("at"))
    {
        var coords = parts[1][3..].Split(',').Select(int.Parse).ToArray();

        rule.values.Add((getOrAddLocation(location), 1));
        rule.result0 = coords[0];
        rule.result1 = coords[1];
    }
    else if (parts[1].Contains("from"))
    {
        var subparts = parts[1].Split(" from ");
        var coords = subparts[0].Split(',').Select(int.Parse).ToArray();
        var otherLocation = subparts[1];

        rule.values.Add((getOrAddLocation(location), 1));
        rule.values.Add((getOrAddLocation(otherLocation), -1));
        rule.result0 = coords[0];
        rule.result1 = coords[1];
    }
    else if (parts[1].StartsWith("between"))
    {
        var locations = parts[1][8..].Split(" and ");

        rule.values.Add((getOrAddLocation(location), -2));
        rule.values.Add((getOrAddLocation(locations[0]), 1));
        rule.values.Add((getOrAddLocation(locations[1]), 1));
    }
    rules.Add(rule);
}

// build table
table = new double[rules.Count][];
for (var i = 0; i < rules.Count; i++)
{
    table[i] = new double[columnIndex.Count + 2];
    foreach (var (col, val) in rules[i].values)
        table[i][col] = val;

    table[i][columnIndex.Count] = rules[i].result0;
    table[i][columnIndex.Count + 1] = rules[i].result1;
}

// solve
var pivot = 0;
for (var col = 0; col < columnIndex.Count && pivot < rules.Count; col++)
{
    if (Math.Abs(table[pivot][col]) < 1e-9)
        for (var y = pivot; y < rules.Count; y++)
            if (Math.Abs(table[y][col]) > 1e-9)
            {
                swapRows(y, pivot);
                break;
            }

    if (Math.Abs(table[pivot][col]) > 1e-9)
    {
        // scale col pivot to 1
        if (table[pivot][col] != 1)
        {
            var scale = 1 / table[pivot][col];
            for (var x = col; x < table[pivot].GetLength(0); x++)
                table[pivot][x] *= scale;
            table[pivot][col] = 1;
        }

        // combine rows to set other cols to 0
        for (var y = 0; y < table.GetLength(0); y++)
            if (y != pivot && Math.Abs(table[y][col]) > 1e-9)
            {
                var factor = table[y][col];
                for (var x = col; x < table[pivot].GetLength(0); x++)
                    table[y][x] -= table[pivot][x] * factor;
            }

        pivot++;
    }
}

var xIndex = columnIndex["X"];
for (var y = 0; y < table.GetLength(0); y++)
    if (table[y][xIndex] == 1)
        Console.Write($"{table[y][columnIndex.Count]},{table[y][columnIndex.Count + 1]}");

int getOrAddLocation(string name)
{
    if (!columnIndex.TryGetValue(name, out var id))
    {
        id = columnIndex.Count;
        columnIndex[name] = id;
    }
    return id;
}

void swapRows(int from, int to)
{
    (table[from], table[to]) = (table[to], table[from]);
}

class Rule
{
    public List<(int col, int val)> values = new(3);
    public int result0;
    public int result1;
}