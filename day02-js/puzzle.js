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

/** @typedef {string} Input */
/** @typedef {number} Result */

/** @typedef {{ [key: string]: number }} ColorDistances */
/** @typedef {{ [key: string]: ColorDistances }} Distances */

function getDistances() {
  const waypoints = "roygbvroygbv";
  const /** @type {Distances} */ distances = {};
  for (const src of waypoints.slice(0, 6)) {
    const start = waypoints.indexOf(src) + 1;
    const slice = waypoints.slice(start, start + 5);
    const /** @type {ColorDistances} */ colorDistances = { [src]: 6 };
    for (const dest of slice) {
      colorDistances[dest] = slice.indexOf(dest) + 1;
    }
    distances[src] = colorDistances;
  }
  return distances;
}

/**
 * @param {string|string[]} colors
 * @param {Distances} distances
 */
function getTotalDistance(colors, distances) {
  let distance = 0;
  let position = "r";
  for (const color of colors) {
    distance += distances[position][color];
    position = color;
  }
  return distance;
}

/** @type {ParseInput} */
export function parseInput(rawInput) {
  return rawInput;
}

/** @type {RunPuzzle} */
export function runPartOne(input) {
  return getTotalDistance(input, getDistances());
}

/** @type {RunPuzzle} */
export function runPartTwo(input) {
  const distances = getDistances();
  const sorted = input.split("").sort((a, b) => distances.r[b] - distances.r[a]);
  return getTotalDistance(sorted, distances);
}
