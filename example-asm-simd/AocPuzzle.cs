internal abstract class AocPuzzle<TInput, TResult>
{
    protected AocPuzzle(string rawInput) => _input = ParseInput(rawInput);

    public string Run(string part) => part switch
    {
        "part1" => $"Part one result: {RunPartOne()}",
        "part2" => $"Part two result: {RunPartTwo()}",
        _ => $"Unknown part: '{part}'"
    };

    protected readonly TInput _input;

    protected abstract TInput ParseInput(string rawInput);
    protected abstract TResult RunPartOne();
    protected abstract TResult RunPartTwo();
}
