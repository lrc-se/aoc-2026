internal class Puzzle(string rawInput) : AocPuzzle<int[], long>(rawInput)
{
    protected override int[] ParseInput(string rawInput) => [..rawInput.Split('\n').Select(int.Parse)];

    protected override long RunPartOne() => _input.Sum();

    protected override long RunPartTwo()
    {
        (int min, int max) = (int.MaxValue, int.MinValue);
        foreach (int value in _input)
        {
            (min, max) = (Math.Min(min, value), Math.Max(max, value));
        }
        return (long)min * max;
    }
}
