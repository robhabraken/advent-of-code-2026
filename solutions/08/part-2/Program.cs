var lines = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\08\\input.txt");

var seed = lines[0][6..];
long start = int.Parse(lines[1][16..]) - 1;
var length = int.Parse(lines[2][17..]);

var password = string.Empty;

for (long i = start + 100000000000000L, l = 0; l < length; i++, l++)
{
    var index = i;
    while (index >= seed.Length)
        index = previousIndex(index);

    password += seed[(int)index];
}

Console.WriteLine(password);

long previousIndex(long index)
{
    var delta = index - seed.Length;
    var step = (long)((Math.Sqrt(delta * 8 + 1) + 1) / 2);
    var triangular = ((step - 1) * step) / 2;
    return seed.Length + triangular + step * 2 - index - 2;
}