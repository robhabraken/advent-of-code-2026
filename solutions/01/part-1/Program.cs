var lines = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\01\\input.txt");

var ids = new Dictionary<int, int>();

foreach (var line in lines)
{
    var id = int.Parse(line);
    if (ids.ContainsKey(id))
        ids[id]++;
    else
        ids.Add(id, 1);
}

var commonIds = ids.OrderByDescending(i => i.Value).Take(3).ToArray<KeyValuePair<int, int>>();

Console.WriteLine(commonIds[0].Key * commonIds[1].Key * commonIds[2].Key);