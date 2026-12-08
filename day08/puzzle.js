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

/**
 * @typedef Input
 * @property {string} seed
 * @property {number} start
 * @property {number} length
 */
/** @typedef {string} Result */

/** @type {ParseInput} */
export function parseInput(rawInput) {
  const lines = rawInput.split("\n");
  return {
    seed: lines[0].split(": ")[1],
    start: Number(lines[1].split(": ")[1]),
    length: Number(lines[2].split(": ")[1])
  };
}

/** @type {RunPuzzle} */
export function runPartOne(input) {
  const str = input.seed.split("");
  const end = input.start + input.length - 1;
  for (let n = 0; str.length < end; ++n) {
    str.push(...str.slice(n, n * 2 + 1).reverse());
  }
  return str.slice(input.start - 1, end).join("");
}

/** @type {RunPuzzle} */
export function runPartTwo(input) {
  input.start += 100_000_000_000_000;
  const end = input.start + input.length - input.seed.length - 1;
  const steps = Math.round(Math.sqrt(end * 2));
  const minLength = steps * 2;
  const str = new Int8Array(minLength);
  let i = 0;
  for (; i < input.seed.length; ++i) {
    str[i] = input.seed[i].charCodeAt(0);
  }
  for (let n = 0; i < minLength; ++n) {
    for (const charCode of str.slice(n, n * 2 + 1).reverse()) {
      str[i++] = charCode;
    }
  }
  const offset = steps + (steps * (steps + 1)) / 2 - end - 1;
  const pwd = [...str.slice(offset, offset + input.length).reverse()];
  return pwd.map(charCode => String.fromCharCode(charCode)).join("");
}
