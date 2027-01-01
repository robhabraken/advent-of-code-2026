using System.Diagnostics;

var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\11\\input.txt");

var instructions = new List<Instruction>();
var answer = 0L;
measure();
void measure()
{
var stopwatch = new Stopwatch();

var measurements = new List<double>();
for (var i = 0; i < 100; i++)
{
stopwatch.Start();
solve();
stopwatch.Stop();
measurements.Add(stopwatch.Elapsed.TotalMilliseconds);
stopwatch.Reset();
}

measurements.Sort();
measurements.RemoveAt(0);
measurements.RemoveAt(measurements.Count - 1);

Console.WriteLine($"Trimmed mean time to find the solution: {Math.Round(measurements.Average(), 4)} ms");
}

void solve()
{
    instructions = new List<Instruction>();

    foreach (var line in input)
        instructions.Add(new Instruction(line));
    instructions.Reverse();

    var locationIdRanges = new List<(long from, long to)> { (2026, 2026) };
    var newRangeList = new List<(long from, long to)>();

    foreach (var instruction in instructions)
    {
        newRangeList.Clear();
        foreach (var acc in locationIdRanges)
            instruction.Reverse(acc, newRangeList);

        if (instruction.conditional)
        {
            // sort in-place
            newRangeList.Sort((a, b) => a.from.CompareTo(b.from));

            // merge in-place
            int index = 0;
            var current = newRangeList[0];

            for (var i = 1; i < newRangeList.Count; i++)
            {
                var next = newRangeList[i];
                if (next.from <= current.to + 1)
                {
                    if (next.to > current.to)
                        current.to = next.to;
                }
                else
                {
                    newRangeList[index++] = current;
                    current = next;
                }
            }
            newRangeList[index++] = current;

            // trim the stale, unmerged tail left over after overwriting the front of the list
            newRangeList.RemoveRange(index, newRangeList.Count - index);
        }

        // swap the two lists to reuse their memory next iteration
        (locationIdRanges, newRangeList) = (newRangeList, locationIdRanges);
    }

    answer = 0L;
    foreach (var (from, to) in locationIdRanges)
        answer += to - from + 1;
}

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

    public void Reverse((long from, long to) acc, List<(long, long)> resultSet)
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
            // if the previous acc range completely satisfied the condition, transform the entire range
            if ((conditionOperator.Equals('<') && previousAcc.to < conditionValue) ||
                (conditionOperator.Equals('>') && previousAcc.from > conditionValue))
                resultSet.Add(previousAcc);

            // else if the previous range partially satisfied the condition, split up the range to keep the part that did
            else if (conditionOperator.Equals('<') && previousAcc.from <= conditionValue - 1)
                resultSet.Add((previousAcc.from, conditionValue - 1));
            else if (conditionOperator.Equals('>') && conditionValue + 1 <= previousAcc.to)
                resultSet.Add((conditionValue + 1, previousAcc.to));

            // if the acc range doesn't satisfy the condition at all, that range stays (the same)
            if ((conditionOperator.Equals('<') && acc.from >= conditionValue) ||
                (conditionOperator.Equals('>') && acc.to <= conditionValue))
                resultSet.Add(acc);

            // else if the acc range partially satisfies the condition, keep the part that doesn't (this is carried over past the instruction)
            else if (conditionOperator.Equals('<') && acc.to >= conditionValue)
                resultSet.Add((conditionValue, acc.to));
            else if (conditionOperator.Equals('>') && acc.from <= conditionValue)
                resultSet.Add((acc.from, conditionValue));
        }
    }
}