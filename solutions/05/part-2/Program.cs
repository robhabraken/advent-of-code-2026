var buttons = File.ReadAllText("..\\..\\..\\..\\..\\..\\..\\advent-of-code-2026-io\\05\\input.txt").Split(' ');

var possibleValues = new HashSet<int>() { 0 };

while (true)
{
    var count = possibleValues.Count;

    var newValues = new HashSet<int>();
    foreach (var value in possibleValues)
        tryButtons(value, newValues);

    foreach (var value in newValues)
        possibleValues.Add(value);

    if (possibleValues.Count == count)
        break; // pressing any of the available buttons didn't add new values so we can stop here
}

var sum = 0;
foreach (var value in possibleValues)
    sum += value;

Console.WriteLine(sum);

void tryButtons(int value, HashSet<int> newValues)
{ 
    for (var i = 0; i < buttons.Length; i++)
    {
        var newValue = press(value, buttons[i]);

        if (newValue != value)
            newValues.Add(newValue);
    }
}

static int press(int value, string button)
{
    var newValue = button switch
    {
        "[oct]" => oct(value),
        "[bksp]" => bksp(value),
        ['[', '*', var d, ']'] => multiply(value, d - '0'),
        ['[', '/', var d, ']'] => divide(value, d - '0'),
        ['[', _, '-', '>', _, ']'] => replace(value, button),
        _ => append(value, button[1] - '0')
    };

    return newValue > 9999 ? value : newValue;
}

static int append(int value, int button) => value * 10 + button;

static int multiply(int value, int multiplier) => value * multiplier;

static int divide(int value, int divisor) => value / divisor;

static int replace(int value, string button) => int.Parse($"{value}".Replace(button[1], button[4]));

static int oct(int value) => int.Parse(Convert.ToString(value, 8));

static int bksp(int value) => value / 10;