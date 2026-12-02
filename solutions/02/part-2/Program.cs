var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\02\\input.txt")[0];

var position = 0;
var distance = 0;

var sorted = from instruction in input
             let pos = Array.IndexOf([.. "oygbvr"], instruction)
             orderby pos descending
             select instruction;

foreach (var instruction in sorted)
{
    var newPos = "roygbv".IndexOf(instruction);
    var delta = newPos - position;
    distance += delta + (delta <= 0 ? 6 : 0);
    position = newPos;
}

Console.WriteLine(distance);