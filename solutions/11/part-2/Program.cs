var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\11\\input.txt");

var instructions = new List<Instruction>();

foreach (var line in input)
    instructions.Add(new Instruction(line));
instructions.Reverse();

var locationIdRanges = new List<(long from, long to)> { (2026, 2026) };
var newRangeList = new List<(long from, long to)>();
var oldRangeList = new List<(long from, long to)>();

foreach (var instruction in instructions)
{
    newRangeList.Clear();
    oldRangeList.Clear();
    foreach (var acc in locationIdRanges)
        instruction.Reverse(acc, newRangeList, oldRangeList);

    // only stitch or reverse if the range collection expanded
    if (locationIdRanges.Count != newRangeList.Count + oldRangeList.Count)
    {
        // copy over the old range list to the new range list if only the old range list holds values
        if (newRangeList.Count == 0)
            newRangeList.AddRange(oldRangeList);

        // if boths lists are filled, reverse sublists if necessary and concatenate ranges in the right order 
        else if (oldRangeList.Count > 0)
        {
            if (newRangeList.Count > 1 && newRangeList[0].from > newRangeList[1].from)
                newRangeList.Reverse();

            if (oldRangeList.Count > 1 && oldRangeList[0].from > oldRangeList[1].from)
                oldRangeList.Reverse();

            // stitch ranges where lists touch
            if (oldRangeList[0].from > newRangeList[^1].from)
            {
                if (oldRangeList[0].from > newRangeList[^1].from &&
                    oldRangeList[0].from <= newRangeList[^1].to + 1)
                {
                    oldRangeList[0] = (newRangeList[^1].from, oldRangeList[0].to);
                    newRangeList.RemoveAt(newRangeList.Count - 1);
                }

                newRangeList.AddRange(oldRangeList);
            }
            else
            {
                if (newRangeList[0].from > oldRangeList[^1].from &&
                    newRangeList[0].from <= oldRangeList[^1].to + 1)
                {
                    newRangeList[0] = (oldRangeList[^1].from, newRangeList[0].to);
                    oldRangeList.RemoveAt(oldRangeList.Count - 1);
                }

                oldRangeList.AddRange(newRangeList);
                newRangeList = [.. oldRangeList];
            }
        }
    }

    else
        newRangeList.AddRange(oldRangeList);

    // swap the two lists to reuse their memory next iteration
    (locationIdRanges, newRangeList) = (newRangeList, locationIdRanges);
}

var answer = 0L;
foreach (var (from, to) in locationIdRanges)
    answer += to - from + 1;

Console.WriteLine(answer);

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

    public void Reverse((long from, long to) acc, List<(long, long)> resultSet, List<(long, long)> oldSet)
    {
        (long from, long to) previousAcc = (0, 0);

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

        if (previousAcc.from > previousAcc.to)
            (previousAcc.from, previousAcc.to) = (previousAcc.to, previousAcc.from);

        if (!conditional)
            resultSet.Add(previousAcc);
        else
        {
            bool hasPartial = false;
            long from = 0;
            long to = 0;

            // if the previous acc range completely satisfied the condition, transform the entire range
            if ((conditionOperator.Equals('<') && previousAcc.to < conditionValue) ||
                (conditionOperator.Equals('>') && previousAcc.from > conditionValue))
                resultSet.Add(previousAcc);

            // else if the previous range partially satisfied the condition, split up the range to keep the part that did
            else if (conditionOperator.Equals('<') && previousAcc.from <= conditionValue - 1)
            {
                from = previousAcc.from;
                to = conditionValue - 1;
                hasPartial = true;
            }
            else if (conditionOperator.Equals('>') && conditionValue + 1 <= previousAcc.to)
            {
                from = conditionValue + 1;
                to = previousAcc.to;
                hasPartial = true;
            }

            // if the acc range doesn't satisfy the condition at all, that range stays (the same)
            if ((conditionOperator.Equals('<') && acc.from >= conditionValue) ||
                (conditionOperator.Equals('>') && acc.to <= conditionValue))
                oldSet.Add(acc);

            // else if the acc range partially satisfies the condition, keep the part that doesn't (this is carried over past the instruction)
            else if (conditionOperator.Equals('<') && conditionValue <= acc.to)
            {
                if (!hasPartial)
                    from = conditionValue;
                to = acc.to;
                hasPartial = true;
            }
            else if (conditionOperator.Equals('>') && acc.from <= conditionValue)
            {
                from = acc.from;
                if (!hasPartial)
                    to = conditionValue;
                hasPartial = true;
            }

            // potentially partial range built up, add to collection
            if (hasPartial)
                resultSet.Add((from, to));
        }
    }
}