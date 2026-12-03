var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\03\\input.txt");

var squares = 0;
for (var y = 0; y < input.Length - 1; y++)
    for (var x = 0; x < input[y].Length - 1; x++)
        if (input[y][x].Equals('#'))
            for (var y1 = y + 1; y1 < input.Length; y1++)
                if (input[y1][x].Equals('#'))
                    if (x + y1 - y < input[y].Length && input[y][x + y1 - y].Equals('#') && input[y1][x + y1 - y].Equals('#'))
                        squares++;

Console.WriteLine(squares);