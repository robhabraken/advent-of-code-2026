var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\02\\input.txt")[0];

var position = 0;
var distance = 0;

foreach (var instruction in input)
{
    var newPos = "roygbv".IndexOf(instruction);
    var delta = newPos - position;
    distance += delta + (delta <= 0 ? 6 : 0);
    position = newPos;
}

Console.WriteLine(distance);