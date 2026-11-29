module Puzzle

open System

let parseInput (rawInput: string) = rawInput.Split('\n') |> Array.map int

let runPartOne input =
    input
    |> Array.sum
    |> int64

let runPartTwo input =
    input
    |> Array.fold
        (fun (lo, hi) value -> min lo value, max hi value)
        (Int32.MaxValue, Int32.MinValue)
    |> fun (lo, hi) -> int64 lo * int64 hi
