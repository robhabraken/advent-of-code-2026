var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\08\\input.txt");

var seed = input[0][6..];
var start = int.Parse(input[1][16..]);
var length = int.Parse(input[2][17..]);

var step = 1;
while (seed.Length < start + length)
    seed += reverse(seed.Substring(step - 1, step++));

Console.WriteLine(seed.Substring(start - 1, length));

static string reverse(string s)
{
    var chars = s.ToCharArray();
    Array.Reverse(chars);
    return new string(chars);
}