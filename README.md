Advent of Code 2026
===================

[Solutions](#puzzles) for the 2026 edition of [Advent of Code](https://adventofcode.com/).

Included are .NET 11, good ol' JS, assembly and some SIMD, because why not.


Setup
-----

The repo includes a number of base [examples](#examples) in C# and F# for .NET 11 as well as Node-based JavaScript, neither with any external dependencies, plus two special ones integrating [x64 assembly](#x64-assembly) with C#. As usual the idea is to reuse common infrastructure code between solutions, only modifying functions in the puzzle file and adding more files when necessary. The setup is very similar to [last year's](https://github.com/lrc-se/aoc-2025) common code, with the addition of JS and SIMD.

Part selection is made via the first command line argument, which is recognized as follows (any other value will abort execution):

- `part1`: only runs part one
- `part2`: only runs part two

The input file is passed in the second command line argument.

### Run script

The examples also include a shell script *run.sh*, which will time the execution of the solution. It has the following syntax:

`run.sh part [mode] [testsuffix]`

- `part`: which part to run
- `mode`:
  - `test`: activates test mode
  - `rel`: builds the solution in release mode, where applicable
  - `test-rel`: combines `test` and `rel`
- `testsuffix`: suffix to add to test input filename when in test mode

If the `mode` argument is omitted, the puzzle will be run in normal mode without release optimizations. Input is read from *input.txt* in normal mode, and from *input-testX.txt* in test mode where *X* is set to the value of `testsuffix`.

### x64 assembly

I've reused last year's C#/x64-asm integration template, which worked rather well. The plan is still to perform input loading and parsing in managed code and then offload the actual algorithm to native code. Hopefully it will see more use this time around!

The run script for the asm examples includes build steps for assembling with NASM and linking with GoLink, both of which need to be in the current path. This build chain is specific for the `win64` platform and the actual assembly code also uses the `win64` calling convention, so both need to be adjusted for other platforms. (The reason why I have a *bash* script under `win64` in the first place is that I tend to use Git Bash for all repo-related things, AoC included.)

### Examples

This time I've manufactured a slightly more interesting example puzzle, with the following format:

- __Part 1__: compute the sum of the numbers in the input
- __Part 2__: compute the product of the lowest and highest number in the input

The repo includes the following solution variants for this puzzle:

- __F#__: fully functional
- __JavaScript__: "half-functional", with JSDoc type annotations
- __C#__: LINQ + imperative
- __x64-asm__: two-element stride
- __x64-asm with SIMD__: eight-element stride using AVX2, plus a manual memory management trick in the scaffolding C# in order to avoid paying the penalty of unaligned vector loads

These will serve as templates for the actual puzzles, where I expect to use different ones depending on the nature of the problems and what I feel like on the day in question. We'll see how it goes.


Puzzles
-------

### Day 1 (C#)

Soft LINQ start.

### Day 2 (JavaScript/F#)

Two approaches:
- __JS:__ First compute an index of all individual distances based on positions in a waypoints string segment and then use that in the traversal
- __F#:__ Calculate individual distances during the traversal using (a kind of) modulo arithmetic on a smaller upfront initial index

At this point in the game the performance difference isn't very noticeable.

### Day 3 (C#)

Using a coordinate hash set as per standard and a bunch of loops, only counting in positive directions to avoid duplicates.

### Day 4 (JavaScript)

I first made a recursive solution which worked well for part 1, but then blew up in this year's first exponential explosion in part 2.
Next up was a version based on enumerating possible periods for each color which was entirely workable, but still took a couple of seconds to run.
Third time was the charm, in the form of a simple function which validates repeating segments of increasing length and completes in a jiffy.

### Day 5 (C#)

Taking C# 15's new unions for a spin together with advanced pattern matching, in quite an F#-like manner.

### Day 6 (C#)

Ugh, this was a rough one. I decided early on to call on good old Edsger D. for distance calculations and solved part 1 without much fuss by finding an edge midpoint and then checking which interior light sat at that same midpoint distance from it.
For part 2 I really struggled with finding an approach that would allow for the different possible orientations, going through many versions which all gave more than one answer. At long last I settled on tracing another straight line from the three known coordinates towards the target until it *had* to turn in order to hit the correct length, which gave me two deltas and eight possible coordinates per source, so then it was a simple matter of identifying the one coordinate that appeared in all three sets. Whew.
I'm sure there are more efficient ways of doing all of this, such as caching path length lookups, but both parts already exhibit noise-floor-adjacent speeds and I feel quite done with this day now...

### Day 7

*(In progress)*

### Day 8 (JavaScript)

Part 1 was easily solved by actually constructing the string, but I had a strong inkling of what part 2 would entail – and it did.
Usually such big numbers involve a period of some kind, but I couldn't find one due to the reversals. Eventually I realized that I only needed to build as much of the string as was necessary to perform the append operation which would cover the password location, so a bit of math later I had a working solution which I then made more performant by pre-allocating a byte array and only storing character codes. It could be optimized further, but it "only" requires 28MB of memory and is very fast, so I'll leave it.

Conclusion
----------

TBA
