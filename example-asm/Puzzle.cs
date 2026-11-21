using System.Runtime.InteropServices;

internal partial class Puzzle(string rawInput) : AocPuzzle<int[], long>(rawInput)
{
    [LibraryImport("bin/puzzle.dll")]
    private static partial int PartOne(int length, [In] int[] input);

    [LibraryImport("bin/puzzle.dll")]
    private static partial long PartTwo(int length, [In] int[] input);

    protected override int[] ParseInput(string rawInput) => [..rawInput.Split('\n').Select(int.Parse)];

    protected override long RunPartOne() => PartOne(_input.Length, _input);

    protected override long RunPartTwo() => PartTwo(_input.Length, _input);
}
