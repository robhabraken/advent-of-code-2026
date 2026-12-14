var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\11\\input.example");

var instructionCounter = 0;

var pi = 2026L;
var instructions = new List<Instruction>();

foreach (var line in input)
    instructions.Add(new Instruction(line));
instructions.Reverse();

var locationIDs = new HashSet<long>() { pi };
foreach (var instruction in instructions)
{
    Console.WriteLine(++instructionCounter);

    var newList = new HashSet<long>();
    foreach (var acc in locationIDs)
    {
        var discover = instruction.Reverse(acc);
        foreach (var test in discover)
            newList.Add(test);
    }

    locationIDs = [.. newList];

    Console.WriteLine($"number of IDs: {locationIDs.Count}");

    foreach (var l in locationIDs)
        Console.Write($"{l} ");
    Console.WriteLine();
    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine(locationIDs.Count);

class Range(long from, long to)
{
    public long from = from;
    public long to = to;

    public static List<Range> ApplyInstruction(Range r, Instruction i)
    {
        var newRanges = new List<Range>();

        if (!i.conditional)
        {
            newRanges.Add(new Range(i.Reverse(r.from)[0], i.Reverse(r.to)[0]));
        }
        else
        {
            // if contiditionalvalue equals the input we keep it
            // if applying it drops it 
        }

        return newRanges;
    }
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

    public List<long> Reverse(long acc)
    {
        var resultSet = new List<long>();

        long newValue;
        if (add)
            newValue = acc - value;
        else
            newValue = value - acc;

        if (!conditional)
            resultSet.Add(newValue);
        else
        {
            if ((conditionOperator.Equals('<') && newValue < conditionValue) ||
                (conditionOperator.Equals('>') && newValue > conditionValue))
                resultSet.Add(newValue);

            if ((conditionOperator.Equals('<') && acc >= conditionValue) ||
                (conditionOperator.Equals('>') && acc <= conditionValue))
                resultSet.Add(acc);
        }

        return resultSet;
    }
}