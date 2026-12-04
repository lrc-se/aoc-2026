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

/** @typedef {string[]} Input */
/** @typedef {number} Result */

/**
 * @param {string} segment1
 * @param {string} segment2
 */
function isMatch(segment1, segment2) {
  for (let i = 0; i < segment2.length; ++i) {
    if (segment1[i] !== segment2[i] && segment1[i] !== "?" && segment2[i] !== "?") {
      return false;
    }
  }
  return true;
}

/**
 * @param {string} label
 */
function getMinInstructionCount(label) {
  for (let length = 1; length < label.length; ++length) {
    let matches = true;
    const segments = [label.slice(0, length)];
    for (let i = length; i < label.length; i += length) {
      const curSegment = label.slice(i, i + length);
      if (segments.some(segment => !isMatch(segment, curSegment))) {
        matches = false;
        break;
      }
      segments.push(curSegment);
    }
    if (matches) {
      return length;
    }
  }
  return label.length;
}

/** @type {ParseInput} */
export function parseInput(rawInput) {
  return rawInput.split("\n");
}

/** @type {RunPuzzle} */
export function runPartOne(input) {
  return input.reduce((length, label) => length + getMinInstructionCount(label), 0);
}

/** @type {RunPuzzle} */
export function runPartTwo(input) {
  return getMinInstructionCount(input.join(""));
}
