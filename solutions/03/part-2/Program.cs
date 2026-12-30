var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\03\\input.txt");

var height = input.Length;
var width = input[0].Length;

var trees = new List<(int y, int x)>();
for (var y = 0; y < height; y++)
    for (var x = 0; x < width; x++)
        if (input[y][x].Equals('#'))
            trees.Add((y, x));

var squares = 0;
for (var i = 0; i < trees.Count; i++)
{
    var (y, x) = trees[i];
    for (var j = i + 1; j < trees.Count; j++)
    {
        var (y1, x1) = trees[j];
        var deltaY = y1 - y;
        var deltaX = x1 - x;

        if (x1 > x && y + deltaX >= 0 && x - deltaY >= 0 && y1 + deltaX >= 0 && x1 - deltaY >= 0 &&
            y + deltaX < height && y1 + deltaX < height && x - deltaY < width && x1 - deltaY < width &&
            input[y + deltaX][x - deltaY].Equals('#') && input[y1 + deltaX][x1 - deltaY].Equals('#'))
            squares++;
    }
}

Console.WriteLine(squares);