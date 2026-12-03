var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\03\\input.txt");

var trees = new List<(int y, int x)>();
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[y].Length; x++)
        if (input[y][x].Equals('#'))
            trees.Add((y, x));

var squares = 0;
foreach (var (y, x) in trees)
    foreach (var (y1, x1) in trees.Where(t => t.x > x && t.y >= y))
    {
        var deltaY = y1 - y;
        var deltaX = x1 - x;
        if (y + deltaY >= 0 && x - deltaY >= 0 && y1 + deltaX >= 0 && x1 - deltaY >= 0 &&
            y + deltaX < input.Length && y1 + deltaX < input.Length &&
            x - deltaY < input[y].Length && x1 - deltaY < input[y].Length &&
            input[y + deltaX][x - deltaY].Equals('#') && input[y1 + deltaX][x1 - deltaY].Equals('#'))
            squares++;
    }

Console.WriteLine(squares);