using System.Runtime.InteropServices;
using Connections = System.Collections.Generic.Dictionary<int, System.Collections.Generic.HashSet<int>>;
using Coord = (int X, int Y);

internal class Puzzle(string rawInput) : AocPuzzle<Connections, string>(rawInput)
{
    private int GetShortestPath(int startLight, int endLight)
    {
        int minLength = int.MaxValue;
        int curLength = 0;
        int curLight = startLight;
        HashSet<int> visited = [];
        Dictionary<int, int> unvisited = new() { [curLight] = 0 };

        while (true)
        {
            foreach (int nextLight in _input[curLight])
            {
                if (!visited.Contains(nextLight))
                {
                    int nextLength = curLength + 1;
                    if (nextLength < minLength)
                        unvisited[nextLight] = nextLength;
                }
            }

            visited.Add(curLight);
            if (curLight == endLight)
                minLength = curLength;

            unvisited.Remove(curLight);
            if (unvisited.Count == 0)
                break;

            int curMin = int.MaxValue;
            foreach (var (light, length) in unvisited)
            {
                if (length < curMin)
                {
                    curMin = length;
                    curLight = light;
                }
            }

            curLength = curMin;
        }

        return minLength;
    }

    private int GetMidLight(int midLength)
    {
        var corner = _input.First(item => item.Value.Count == 2);
        int curLight = corner.Value.First();
        int prevLight = corner.Key;
        for (int i = 1; i < midLength; ++i)
        {
            int nextLight = _input[curLight].First(light => light != prevLight && _input[light].Count == 3);
            prevLight = curLight;
            curLight = nextLight;
        }
        return curLight;
    }

    private Coord[] GetTargetCoords(int target, int startLight, Coord startCoord)
    {
        int curLight = startLight;
        int dist = GetShortestPath(startLight, target);
        int prevDist = dist;
        int delta1 = 0;
        HashSet<int> offLimits = [startLight];
        bool done;
        do
        {
            done = true;
            foreach (int light in _input[curLight])
            {
                if (!offLimits.Contains(light) && GetShortestPath(light, target) < prevDist)
                {
                    foreach (int light2 in _input[curLight])
                    {
                        if (light2 != light)
                            offLimits.UnionWith(_input[light2]);
                    }
                    done = false;
                    curLight = light;
                    ++delta1;
                    --prevDist;
                    break;
                }
            }
        } while (!done);

        int delta2 = dist - delta1;
        return [
            (startCoord.X + delta1, startCoord.Y + delta2),
            (startCoord.X - delta1, startCoord.Y + delta2),
            (startCoord.X + delta1, startCoord.Y - delta2),
            (startCoord.X - delta1, startCoord.Y - delta2),
            (startCoord.X + delta2, startCoord.Y + delta1),
            (startCoord.X - delta2, startCoord.Y + delta1),
            (startCoord.X + delta2, startCoord.Y - delta1),
            (startCoord.X - delta2, startCoord.Y - delta1)
        ];
    }

    protected override Connections ParseInput(string rawInput)
    {
        Connections connections = [];
        foreach (string line in rawInput.Split('\n'))
        {
            var parts = line.Split('-');
            int fromLight = int.Parse(parts[0]);
            var toLights = parts[1].Split(',').Select(int.Parse).ToHashSet();
            ref var existing = ref CollectionsMarshal.GetValueRefOrAddDefault(connections, fromLight, out bool exists);
            if (exists)
                existing!.UnionWith(toLights);
            else
                existing = toLights;

            foreach (int light in toLights)
            {
                existing = ref CollectionsMarshal.GetValueRefOrAddDefault(connections, light, out exists);
                if (exists)
                    existing!.Add(fromLight);
                else
                    existing = [fromLight];
            }
        }
        return connections;
    }

    protected override string RunPartOne()
    {
        int midLength = (int)Math.Sqrt(_input.Count) / 2;
        int midLight = GetMidLight(midLength);
        foreach (var (light, _) in _input.Where(item => item.Value.Count == 4))
        {
            if (GetShortestPath(light, midLight) == midLength)
                return light.ToString();
        }
        return "???";
    }

    protected override string RunPartTwo()
    {
        int target;
        Coord[] coords;
        if (_input.Count == 9)
        {
            target = 7;
            coords = [(11, 20), (10, 22), (12, 20)];
        }
        else
        {
            target = 2026;
            coords = [(47, 30), (29, 59), (56, 35)];
        }
        var targetCoords1 = GetTargetCoords(target, 1, coords[0]);
        var targetCoords2 = GetTargetCoords(target, 2, coords[1]);
        var targetCoords3 = GetTargetCoords(target, 3, coords[2]);
        var (x, y) = targetCoords1.Intersect(targetCoords2).Intersect(targetCoords3).First();
        return $"{x},{y}";
    }
}
