var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\11\\input.txt");

var instructionCounter = 0;

var pi = 2026L;
var piRange = new Range(2026, 2026);
var instructions = new List<Instruction>();

foreach (var line in input)
    instructions.Add(new Instruction(line));
instructions.Reverse();

var locationIDs = new HashSet<long>() { pi };
var locationIdRanges = new List<Range>() { piRange };
foreach (var instruction in instructions)
{
    Console.WriteLine(++instructionCounter);

    //// start test
    //var newList = new HashSet<long>();
    //foreach (var acc in locationIDs)
    //{
    //    var discover = instruction.Reverse(acc);
    //    foreach (var test in discover)
    //        newList.Add(test);
    //}

    //locationIDs = [.. newList];
    //// end test

    var newRangeList = new List<Range>();
    foreach (var acc in locationIdRanges)
    {
        var discover = instruction.Reverse(acc);
        foreach (var test in discover)
            newRangeList.Add(test);
    }

    locationIdRanges = [.. newRangeList];
    
    if (instruction.conditional)
    {
        locationIdRanges = mergeRanges(locationIdRanges);
    }

    //// test start
    //foreach (var range in locationIdRanges)
    //{
    //    for (var r = range.from; r <= range.to; r++)
    //    {
    //        if (!locationIDs.Contains(r))
    //            Console.WriteLine($"Range algo found one item too many: {r} on rule {instruction.value}, {instruction.conditional}, {instruction.conditionValue}");
    //    }
    //}
    //foreach (var loc in locationIDs)
    //{
    //    var found = false;
    //    foreach (var range in locationIdRanges)
    //    {
    //        if (range.from <= loc && range.to >= loc)
    //        {
    //            found = true; break;
    //        }
    //    }

    //    if (!found)
    //        Console.WriteLine($"Range algo found one item too few: {loc} on rule {instruction.value}, {instruction.conditional}, {instruction.conditionValue}");
    //}
    //// end test

    // Console.WriteLine($"number of IDs: {locationIDs.Count}");

    //foreach (var l in locationIDs)
    //    Console.Write($"{l} ");
    //Console.WriteLine();

    //foreach (var r in locationIdRanges)
    //{
    //    Console.WriteLine($"{r.from} - {r.to}");
    //}
}

var counter = 0L;
foreach (var range in locationIdRanges)
{
    //Console.WriteLine($"{range.from} > {range.to} = {Math.Abs(range.to - range.from) + 1}");
    counter += Math.Abs(range.to - range.from) + 1;
}

//Console.WriteLine();
//Console.WriteLine(locationIDs.Count);
Console.WriteLine(counter);

// refactor
static List<Range> mergeRanges(List<Range> ranges)
{
    var sorted = ranges.OrderBy(r => r.from).ToList();

    var merged = new List<Range> { sorted[0] };

    for (var i = 1; i < sorted.Count; i++)
    {
        var current = sorted[i];
        var lastMerged = merged[^1];

        if (current.from <= lastMerged.to + 1)
        {
            if (current.to > lastMerged.to)
                lastMerged.to = current.to;
        }
        else
        {
            merged.Add(current);
        }
    }

    return merged;
}

class Instruction
{
    public bool add;
    public long value;

    public bool conditional = false;
    public char conditionOperator;
    public long conditionValue;

    public Instruction(string str)
    {
        str = str[6..];
        if (str.Contains("if"))
        {
            var split = str.Split(" if ");
            str = split[0];
            conditional = true;
            conditionOperator = split[1][4];
            conditionValue = long.Parse(split[1][6..]);
        }

        add = str.Contains('+');
        var elements = str.Split(' ');
        if (add)
            value = long.Parse(elements[2]);
        else
            value = long.Parse(elements[0]);
    }

    public long Apply(long acc)
    {
        if (conditional &&
            ((conditionOperator.Equals('<') && acc >= conditionValue) ||
                (conditionOperator.Equals('>') && acc <= conditionValue)))
            return acc;
        else if (add)
            return acc + value;
        else
            return value - acc;
    }

    //public List<long> Reverse(long acc)     // method to be deleted once the range function works properly
    //{
    //    var resultSet = new List<long>();

    //    long newValue;
    //    if (add)
    //        newValue = acc - value;
    //    else
    //        newValue = value - acc;

    //    if (!conditional)
    //        resultSet.Add(newValue);
    //    else
    //    {
    //        if ((conditionOperator.Equals('<') && newValue < conditionValue) ||
    //            (conditionOperator.Equals('>') && newValue > conditionValue))
    //            resultSet.Add(newValue);

    //        if ((conditionOperator.Equals('<') && acc >= conditionValue) ||
    //            (conditionOperator.Equals('>') && acc <= conditionValue))
    //            resultSet.Add(acc);
    //    }

    //    return resultSet;
    //}

    public List<Range> Reverse(Range acc)
    {
        var resultSet = new List<Range>();

        var previousAcc = new Range(0, 0);
        if (add)
        {
            previousAcc.from = acc.from - value;
            previousAcc.to = acc.to - value;
        }
        else
        {
            previousAcc.from = value - acc.from;
            previousAcc.to = value - acc.to;
        }
        previousAcc.Sort();

        if (!conditional)
            resultSet.Add(previousAcc);
        else
        {
            // if the previous acc range completely satisfied the condition, transform the entire range
            if (((conditionOperator.Equals('<') && previousAcc.from < conditionValue) ||
                 (conditionOperator.Equals('>') && previousAcc.from > conditionValue)) &&
                ((conditionOperator.Equals('<') && previousAcc.to < conditionValue) ||
                 (conditionOperator.Equals('>') && previousAcc.to > conditionValue)))
                resultSet.Add(previousAcc);

            // if the acc range didn't satisfy the condition at all, the range stays the same
            if (((conditionOperator.Equals('<') && acc.from >= conditionValue) ||
                 (conditionOperator.Equals('>') && acc.from <= conditionValue)) &&
                ((conditionOperator.Equals('<') && acc.to >= conditionValue) ||
                 (conditionOperator.Equals('>') && acc.to <= conditionValue)))
                resultSet.Add(acc);

            // if the previous range fell around the condition, split up the range
            if (previousAcc.from <= conditionValue && previousAcc.to >= conditionValue)
            {
                if (conditionOperator.Equals('<'))
                {
                    if (previousAcc.from <= conditionValue - 1)
                        resultSet.Add(new Range(previousAcc.from, conditionValue - 1));
                    if (conditionValue <= acc.to)
                        resultSet.Add(new Range(conditionValue, acc.to));
                }
                else if (conditionOperator.Equals('>'))
                {
                    if (acc.from <= conditionValue)
                        resultSet.Add(new Range(acc.from, conditionValue));
                    if (conditionValue + 1 <= previousAcc.to)
                        resultSet.Add(new Range(conditionValue + 1, previousAcc.to));
                }
            }
        }

        foreach (var range in resultSet)
            range.Sort();

        return resultSet;
    }
}

class Range(long from, long to)
{
    public long from = from;
    public long to = to;

    public void Sort()
    {
        if (from > to)
        {
            (from, to) = (to, from);
        }
    }
}