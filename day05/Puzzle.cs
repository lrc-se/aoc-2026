using System.Text.RegularExpressions;

internal record Number(int Value);
internal record Multiply(int Value);
internal record Divide(int Value);
internal record Replace(char From, char To);
internal record Octal;
internal record Backspace;

internal readonly union Button(Number, Multiply, Divide, Replace, Octal, Backspace);

internal partial class Puzzle(string rawInput) : AocPuzzle<Button[], int>(rawInput)
{
    private static int PressButton(int value, Button button) => button switch
    {
        Number btn => value * 10 + btn.Value,
        Multiply btn => value * btn.Value,
        Divide btn => value / btn.Value,
        Replace btn => int.Parse(value.ToString().Replace(btn.From, btn.To)),
        Octal => int.Parse(Convert.ToString(value, 8)),
        Backspace => value / 10
    };

    private HashSet<int> GetPossibleNumbers(int presses)
    {
        HashSet<int> numbers = [];

        void Loop(int value, int count)
        {
            if (count == presses)
            {
                numbers.Add(value);
                return;
            }

            foreach (var button in _input)
            {
                Loop(PressButton(value, button), count + 1);
            }
        }

        Loop(0, 0);
        return numbers;
    }

    private HashSet<int> GetAllPossibleNumbers()
    {
        HashSet<int> numbers = [];

        void Loop(int value)
        {
            numbers.Add(value);
            foreach (var button in _input)
            {
                int nextValue = PressButton(value, button);
                if (nextValue < 10000 && !numbers.Contains(nextValue))
                    Loop(nextValue);
            }
        }

        Loop(0);
        return numbers;
    }

    [GeneratedRegex(@"^(\d)->(\d)$")]
    private static partial Regex ReplaceRegex { get; }

    protected override Button[] ParseInput(string rawInput)
        => rawInput.Split(' ')
            .Select<string, Button>(button => button[1..^1] switch
            {
                "oct" => new Octal(),
                "bksp" => new Backspace(),
                string def when def.StartsWith('*') => new Multiply(int.Parse(def[1..])),
                string def when def.StartsWith('/') => new Divide(int.Parse(def[1..])),
                string def when ReplaceRegex.Match(def) is { Success: true } match
                    => new Replace(match.Groups[1].Value[0], match.Groups[2].Value[0]),
                string def => new Number(int.Parse(def))
            })
            .ToArray();

    protected override int RunPartOne() => GetPossibleNumbers(3).Sum();

    protected override int RunPartTwo() => GetAllPossibleNumbers().Sum();
}
