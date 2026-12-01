using System.Runtime.InteropServices;

internal class Puzzle(string rawInput) : AocPuzzle<int[], int>(rawInput)
{
    private Dictionary<int, int> GetCounts()
    {
        Dictionary<int, int> counts = [];
        foreach (int value in _input)
        {
            ++CollectionsMarshal.GetValueRefOrAddDefault(counts, value, out _);
        }
        return counts;
    }

    protected override int[] ParseInput(string rawInput) => [..rawInput.Split('\n').Select(int.Parse)];

    protected override int RunPartOne()
    {
        var sorted = GetCounts().OrderByDescending(pair => pair.Value).ToArray();
        return sorted[0].Key * sorted[1].Key * sorted[2].Key;
    }

    protected override int RunPartTwo()
    {
        var sorted = GetCounts().OrderBy(pair => pair.Value).ToArray();
        return sorted[0].Key * sorted[1].Key * sorted[2].Key;
    }
}
