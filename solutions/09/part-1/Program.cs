var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\09\\input.txt");

var deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

var map = new char[input.Length, input[0].Length];
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        map[y, x] = input[y][x];

deduceShapes();

long printTime = 0;
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        printTime += getBasePrintTime(map[y, x]) * (1 + y * 1 + x * 1000);

Console.WriteLine(printTime);

void deduceShapes()
{
    var changed = true;
    while (changed)
    {
        changed = false;
        for (var y = 0; y < map.GetLength(0); y++)
        {
            for (var x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x].Equals('.'))
                {
                    var obstructions = new bool[4];
                    for (var i = 0; i < 4; i++)
                    {
                        var dY = y + deltaMap[i, 0];
                        var dX = x + deltaMap[i, 1];
                        obstructions[i] = dY < 0 || dY >= map.GetLength(0) || dX < 0 || dX >= map.GetLength(1) || map[dY, dX].Equals('#') ||
                                          (i == 0 && "-LJ".Contains(map[dY, dX])) || (i == 1 && "|FL".Contains(map[dY, dX])) ||
                                          (i == 2 && "-F7".Contains(map[dY, dX])) || (i == 3 && "|7J".Contains(map[dY, dX]));
                    }

                    if (obstructions[0] && obstructions[1]) map[y, x] = '7';
                    else if (obstructions[1] && obstructions[2]) map[y, x] = 'J';
                    else if (obstructions[2] && obstructions[3]) map[y, x] = 'L';
                    else if (obstructions[3] && obstructions[0]) map[y, x] = 'F';
                    else
                    {
                        var up = y < 1 ? '#' : map[y - 1, x];
                        var right = x >= map.GetLength(1) - 1 ? '#' : map[y, x + 1];
                        var down = y >= map.GetLength(0) - 1 ? '#' : map[y + 1, x];
                        var left = x < 1 ? '#' : map[y, x - 1];

                        var upOpen = up.Equals('7') || up.Equals('F') || up.Equals('|');
                        var rightOpen = right.Equals('7') || right.Equals('J') || right.Equals('-');
                        var downOpen = down.Equals('J') || down.Equals('L') || down.Equals('|');
                        var leftOpen = left.Equals('L') || left.Equals('F') || left.Equals('-');

                        var upKnown = y < 1 || !map[y - 1, x].Equals('.');
                        var rightKnown = x >= map.GetLength(1) - 1 || !map[y, x + 1].Equals('.');
                        var downKnown = y >= map.GetLength(0) - 1 || !map[y + 1, x].Equals('.');
                        var leftKnown = x < 1 || !map[y, x - 1].Equals('.');

                        if (upOpen && downOpen) map[y, x] = '|';
                        if (leftOpen && rightOpen) map[y, x] = '-';
                        if (upOpen && rightOpen) map[y, x] = 'L';
                        if (rightOpen && downOpen) map[y, x] = 'F';
                        if (downOpen && leftOpen) map[y, x] = '7';
                        if (leftOpen && upOpen) map[y, x] = 'J';

                        if (!leftOpen && leftKnown && !rightOpen && rightKnown) map[y, x] = '|';
                        if (!upOpen && upKnown && !downOpen && downKnown) map[y, x] = '-';
                    }

                    if (!map[y, x].Equals('.'))
                        changed = true;
                }
            }
        }
    }
}

static int getBasePrintTime(char trace) => trace switch
{ 
    '|' => 2,
    '-' => 3,
    'F' => 5,
    '7' => 7,
    'L' => 11,
    'J' => 13,
    _ => 0
};

