var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\11\\input.txt");

var instructions = new List<Instruction>();

foreach (var line in input)
    instructions.Add(new Instruction(line));
instructions.Reverse();

var locationIdRanges = new List<Range>() { new(2026, 2026) };
foreach (var instruction in instructions)
{
    var newRangeList = new List<Range>();
    foreach (var acc in locationIdRanges)
    {
        var accRanges = instruction.Reverse(acc);
        foreach (var range in accRanges)
            newRangeList.Add(range);
    }

    locationIdRanges = [.. newRangeList];
    
    if (instruction.conditional)
        locationIdRanges = mergeRanges(locationIdRanges);
}

var answer = 0L;
foreach (var range in locationIdRanges)
    answer += range.to - range.from + 1;

Console.WriteLine(answer);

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
            
            // else if the acc range partially satisfies the condition, keep the part that doesn't (this is carried over past the instruction)
            else if (conditionOperator.Equals('<') && acc.to >= conditionValue)
                resultSet.Add(new Range(conditionValue, acc.to));
            else if (conditionOperator.Equals('>') && acc.from <= conditionValue)
                resultSet.Add(new Range(acc.from, conditionValue));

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
            (from, to) = (to, from);
    }
}