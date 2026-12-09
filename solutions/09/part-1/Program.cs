using System.Net.WebSockets;

var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\09\\input.txt");

var deltaMap = new int[4, 2] { { -1, 0 }, { 0, 1 }, { 1, 0 }, { 0, -1 } };

long printTime = 0;

var map = new char[input.Length, input[0].Length];
for (var y = 0; y < input.Length; y++)
    for (var x = 0; x < input[0].Length; x++)
        map[y, x] = input[y][x];


var changed = true;
while (changed)
{
    changed = false;
    for (var y = 0; y < input.Length; y++)
    {
        for (var x = 0; x < input[0].Length; x++)
        {
            if (map[y, x].Equals('.'))
            {
                var obstructions = new bool[4];
                for (var i = 0; i < 4; i++)
                {
                    var dY = y + deltaMap[i, 0];
                    var dX = x + deltaMap[i, 1];
                    obstructions[i] = dY < 0 || dY >= input.Length || dX < 0 || dX >= input[0].Length || map[dY, dX].Equals('#') ||
                                        (i == 0 && (map[dY, dX].Equals('L') || map[dY, dX].Equals('J') || map[dY, dX].Equals('-'))) ||
                                        (i == 1 && (map[dY, dX].Equals('F') || map[dY, dX].Equals('L') || map[dY, dX].Equals('|'))) ||
                                        (i == 2 && (map[dY, dX].Equals('F') || map[dY, dX].Equals('7') || map[dY, dX].Equals('-'))) ||
                                        (i == 3 && (map[dY, dX].Equals('7') || map[dY, dX].Equals('J') || map[dY, dX].Equals('|')));
                }

                if (obstructions[0] && obstructions[1]) map[y, x] = '7';
                else if (obstructions[1] && obstructions[2]) map[y, x] = 'J';
                else if (obstructions[2] && obstructions[3]) map[y, x] = 'L';
                else if (obstructions[3] && obstructions[0]) map[y, x] = 'F';
                else
                {
                    var up = getUp(y, x);
                    var right = getRight(y, x);
                    var down = getDown(y, x);
                    var left = getLeft(y, x);

                    var upOpen = up.Equals('7') || up.Equals('F') || up.Equals('|');
                    var rightOpen = right.Equals('7') || right.Equals('J') || right.Equals('-');
                    var downOpen = down.Equals('J') || down.Equals('L') || down.Equals('|');
                    var leftOpen = left.Equals('L') || left.Equals('F') || left.Equals('-');

                    var upKnown = isUpKnown(y, x);
                    var rightKnown = isRightKnown(y, x);
                    var downKnown = isDownKnown(y, x);
                    var leftKnown = isLeftKnown(y, x);

                    if (upOpen && downOpen) map[y, x] = '|';
                    if (leftOpen && rightOpen) map[y, x] = '-';
                    if (upOpen && rightOpen) map[y, x] = 'L';
                    if (rightOpen && downOpen) map[y, x] = 'F';
                    if (downOpen && leftOpen) map[y, x] = '7';
                    if (leftOpen && upOpen) map[y, x] = 'J';

                    if ( !leftOpen && leftKnown && !rightOpen && rightKnown) map[y, x] = '|';
                    if ( !upOpen && upKnown && !downOpen && downKnown) map[y, x] = '-';
                }

                if (!map[y, x].Equals('.'))
                    changed = true;
            }
        }
    }
}

for (var y = 0; y < input.Length; y++)
{
    for (var x = 0; x < input[0].Length; x++)
    {
        var baseTime = getBasePrintTime(map[y, x]);
        var positionFactor = 1 + y * 1 + x * 1000;
        printTime += baseTime * positionFactor;
        Console.Write(map[y, x]);
    }
    Console.WriteLine();
}

Console.WriteLine(printTime);

char getUp(int y, int x) => y < 1 ? '#' : map[y - 1, x];
char getRight(int y, int x) => x >= input[0].Length - 1 ? '#' : map[y, x + 1];
char getDown(int y, int x) => y >= input.Length - 1 ? '#' : map[y + 1, x];
char getLeft(int y, int x) => x < 1 ? '#' : map[y, x - 1];

bool isUpKnown(int y, int x) => y < 1 || !map[y - 1, x].Equals('.');
bool isRightKnown(int y, int x) => x >= input[0].Length - 1 || !map[y, x + 1].Equals('.');
bool isDownKnown(int y, int x) => y >= input.Length - 1 || !map[y + 1, x].Equals('.');
bool isLeftKnown(int y, int x) => x < 1 || !map[y, x - 1].Equals('.');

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

