var input = File.ReadAllLines("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\11\\input.txt");

var pi = 2026L;
foreach (var line in input)
    pi = new Instruction(line).Apply(pi);

Console.WriteLine(pi);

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
}