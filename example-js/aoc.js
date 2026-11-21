import { readFileSync } from "node:fs";
import { parseInput, runPartOne, runPartTwo } from "./puzzle.js";

const runPuzzle = { part1: runPartOne, part2: runPartTwo }[process.argv[2]];
if (runPuzzle) {
  console.log(
    "Result:",
    runPuzzle(parseInput(readFileSync(process.argv[3], "utf8").trimEnd())),
  );
} else {
  console.log(`Unknown part: '${process.argv[2]}'`);
}
