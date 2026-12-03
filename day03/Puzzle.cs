using Coord = (int X, int Y);

internal record Input(HashSet<Coord> Trees, int Width, int Height);

internal class Puzzle(string rawInput) : AocPuzzle<Input, int>(rawInput)
{
    private int CountSquares(bool allowRotation)
    {
        int count = 0;
        foreach (var (x, y) in _input.Trees)
        {
            int rotation = 0;
            do
            {
                int size = 1;
                while (x + size < _input.Width
                    && y + size + rotation < _input.Height
                    && x - rotation >= 0
                    && y + rotation < _input.Height)
                {
                    if (_input.Trees.Contains((x + size, y + rotation))
                        && _input.Trees.Contains((x - rotation, y + size))
                        && _input.Trees.Contains((x + size - rotation, y + size + rotation)))
                    {
                        ++count;
                    }
                    ++size;
                }
                ++rotation;
            } while (allowRotation && x - rotation >= 0 && y + rotation < _input.Height);
        }
        return count;
    }

    protected override Input ParseInput(string rawInput)
    {
        HashSet<Coord> coords = [];
        var lines = rawInput.Split('\n');
        (int width, int height) = (lines[0].Length, lines.Length);
        for (int y = 0; y < height; ++y)
        {
            for (int x = 0; x < width; ++x)
            {
                if (lines[y][x] == '#')
                    coords.Add((x, y));
            }
        }
        return new(coords, width, height);
    }

    protected override int RunPartOne() => CountSquares(false);

    protected override int RunPartTwo() => CountSquares(true);
}
