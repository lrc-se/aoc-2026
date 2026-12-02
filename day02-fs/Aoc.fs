open System
open Puzzle

let runner part =
    match part with
    | "part1" -> Ok(runPartOne)
    | "part2" -> Ok(runPartTwo)
    | _ -> Error(part)

let args = Environment.GetCommandLineArgs()
match runner args[1] with
| Ok(runPuzzle) ->
    printfn $"Result: {(
        IO.File.ReadAllText(args[2]).TrimEnd()
        |> parseInput
        |> runPuzzle
    )}"
| Error(part) -> printfn $"Unknown part: '{part}'"
