module Puzzle

let private colors = Map ['o', 1; 'y', 2; 'g', 3; 'b', 4; 'v', 5; 'r', 6]

let private getDistance src dest =
    if src = dest then
        6
    else
        let diff = colors[dest] - colors[src]
        if diff > 0 then diff else 6 + diff

let private runPuzzle input =
    let rec loop dist pos colors =
        match colors with
        | color :: nextColors -> loop (dist + getDistance pos color) color nextColors
        | _ -> dist

    loop 0 'r' input

let parseInput = Seq.toList

let runPartOne = runPuzzle

let runPartTwo = List.sortByDescending colors.TryGetValue >> runPuzzle
