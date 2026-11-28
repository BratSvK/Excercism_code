// @ts-check

/**
 * Calculates the sum of the two input arrays.
 *
 * @param {number[]} array1
 * @param {number[]} array2
 * @returns {number} sum of the two arrays
 */
export function twoSum(array1, array2) {
  const GetNumFromArray = (numbers) => {
    let numberAfterSplit = '';
    for(const num of numbers) {
      numberAfterSplit += num + '';
    }

    return +numberAfterSplit;
  }

  return GetNumFromArray(array1) + GetNumFromArray(array2);
}

/**
 * Checks whether a number is a palindrome.
 *
 * @param {number} value
 * @returns {boolean} whether the number is a palindrome or not
 */
export function luckyNumber(value) {
  const reverseNum = (value) => {
    const valString = value + '';
    return +[...valString].reverse().join('');
  }

  return value === reverseNum(value);
}

/**
 * Determines the error message that should be shown to the user
 * for the given input value.
 *
 * @param {string|null|undefined} input
 * @returns {string} error message
 */
export function errorMessage(input) {

    if (!+input && input) {
      return 'Must be a number besides 0';
    } else if (input) {
      return '';
    } else {
      
   return 'Required field';
    }

}
