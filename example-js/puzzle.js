//@ts-check

/**
 * @callback ParseInput
 * @param {string} rawInput
 * @returns {Input}
 */
/**
 * @callback RunPuzzle
 * @param {Input} input
 * @returns {Result}
 */

/** @typedef {number[]} Input */
/** @typedef {number} Result */

/** @type {ParseInput} */
export function parseInput(rawInput) {
  return rawInput.split("\n").map(Number);
}

/** @type {RunPuzzle} */
export function runPartOne(input) {
  return input.reduce((acc, val) => acc + val);
}

/** @type {RunPuzzle} */
export function runPartTwo(input) {
  const minMax = input.reduce(
    (acc, val) => {
      acc.min = Math.min(acc.min, val);
      acc.max = Math.max(acc.max, val);
      return acc;
    },
    { min: Infinity, max: -Infinity },
  );
  return minMax.min * minMax.max;
}
