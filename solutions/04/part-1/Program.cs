var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\04\\input.txt");

var answer = 0;

foreach (var barcode in input)
{
    if (barcode.Replace("?", string.Empty).Length < 2)
    {
        answer += 1;
    }
    else
    {
        var found = false;
        for (var length = 1; length < barcode.Length; length++)
        {
            var test = barcode.Substring(0, length);
            var times = (int)Math.Ceiling(barcode.Length / (double)length);
            var example = string.Concat(Enumerable.Repeat(test, times));

            var result = possible(barcode, example, length);
            if (result)
            {
                answer += length;
                found = true;
                break;
            }
        }

        if (!found)
            answer += barcode.Length;
    }
}

Console.WriteLine(answer);

bool possible(string barcode, string test, int patternLength)
{
    var options = new string[patternLength];
    for (var i = 0; i < patternLength; i++)
        options[i] = string.Empty;

    for (var i = 0; i < barcode.Length; i++)
    {
        if (barcode[i].Equals('?'))
            continue; // possible

        if (barcode[i].Equals(test[i]))
            continue; // possible

        if (!test[i].Equals('?') && !barcode[i].Equals(test[i]))
            return false; // not possible for sure

        // count options per ?
        var pos = i % patternLength;
        if (test[pos].Equals('?') && !barcode[i].Equals('?') && !options[pos].Contains(barcode[i]))
            options[pos] += barcode[i];
    }

    // if there are more
    for (var i = 0; i < patternLength; i++)
        if (options[i] != null && options[i].Length > 1)
            return false;

    return true;
}