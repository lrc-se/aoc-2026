using var puzzle = new Puzzle(File.ReadAllText(args[1]).TrimEnd());
Console.WriteLine(puzzle.Run(args[0]));
