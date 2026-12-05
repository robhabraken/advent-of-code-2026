var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\04\\input.txt");

var instructions = 0;
foreach (var barcode in input)
    if (barcode.Replace("?", string.Empty).Length < 2)
        instructions++; // if only illegible colors or only one color, the pattern always has a length of 1
    else
    {
        var found = false;
        for (var patternLength = 1; patternLength < barcode.Length && !found; patternLength++)
        {
            var pattern = barcode[..patternLength];
            var repeat = (int)Math.Ceiling(barcode.Length / (double)patternLength);
            var output = string.Concat(Enumerable.Repeat(pattern, repeat));

            if (isPossible(barcode, output, patternLength))
            {
                instructions += patternLength;
                found = true;
            }
        }

        if (!found) // if no repeating pattern found, the pattern length equals the barcode length
            instructions += barcode.Length;
    }

Console.WriteLine(instructions);

static bool isPossible(string barcode, string test, int patternLength)
{
    var options = new string[patternLength];
    for (var i = 0; i < patternLength; i++)
        options[i] = string.Empty;

    for (var i = 0; i < barcode.Length; i++)
    {
        if (barcode[i].Equals('?') || barcode[i].Equals(test[i]))
            continue; // still possible

        if (!test[i].Equals('?') && !barcode[i].Equals(test[i]))
            return false; // not possible for sure

        // count instruction options per ? in the pattern
        var pos = i % patternLength;
        if (!options[pos].Contains(barcode[i]))
            options[pos] += barcode[i];
    }

    // if there is more than 1 instruction option for any ? the pattern is invalid
    for (var i = 0; i < patternLength; i++)
        if (options[i] != null && options[i].Length > 1)
            return false;

    return true;
}