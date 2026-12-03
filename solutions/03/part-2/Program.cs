var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\03\\input.txt");

var squares = 0;
for (var y = 0; y < input.Length - 1; y++)
    for (var x = 0; x < input[y].Length - 1; x++)
        if (input[y][x].Equals('#'))
        {
            for (var y1 = y + 1; y1 < input.Length; y1++)
                if (input[y1][x].Equals('#'))
                    if (x + y1 - y < input[y].Length && input[y][x + y1 - y].Equals('#') && input[y1][x + y1 - y].Equals('#'))
                        squares++;

            for (var y1 = y + 1; y1 < input.Length; y1++)
                for (var x1 = x + 1; x1 < input[y].Length; x1++)
                    if (input[y1][x1].Equals('#'))
                    {
                        var deltaY = y1 - y;
                        var deltaX = x1 - x;
                        if (y + deltaY >= 0 && x - deltaY >= 0 && y1 + deltaX >= 0 && x1 - deltaY >= 0 &&
                            y + deltaX < input.Length && y1 + deltaX < input.Length &&
                            x - deltaY < input[y].Length && x1 - deltaY < input[y].Length &&
                            input[y + deltaX][x - deltaY].Equals('#') && input[y1 + deltaX][x1 - deltaY].Equals('#'))
                            squares++;
                    }
        }

Console.WriteLine(squares);