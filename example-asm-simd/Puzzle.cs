using System.Runtime.InteropServices;
using Input = (int Length, ulong Offset);

internal partial class Puzzle(string rawInput) : AocPuzzle<Input, long>(rawInput), IDisposable
{
    [LibraryImport("bin/puzzle.dll")]
    private static partial int PartOne(int length, ulong offset);

    [LibraryImport("bin/puzzle.dll")]
    private static partial long PartTwo(int length, ulong offset);

    protected unsafe override Input ParseInput(string rawInput)
    {
        var lines = rawInput.Split('\n');
        int size = lines.Length * sizeof(int);
        var ptr = NativeMemory.AlignedAlloc((uint)size, 32);
        Span<int> span = new(ptr, size);
        for (int i = 0; i < lines.Length; ++i)
        {
            span[i] = int.Parse(lines[i]);
        }
        return (lines.Length, (ulong)ptr);
    }

    protected override long RunPartOne() => PartOne(_input.Length, _input.Offset);

    protected override long RunPartTwo() => PartTwo(_input.Length, _input.Offset);

    public unsafe void Dispose() => NativeMemory.AlignedFree((void*)_input.Offset);
}
