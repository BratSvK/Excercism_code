// @ts-check
//
// The line above enables type checking for this file. Various IDEs interpret
// the @ts-check directive. It will give you helpful autocompletion when
// implementing this exercise.

/**
 * Determines whether or not you need a licence to operate a certain kind of vehicle.
 *
 * @param {string} kind
 * @returns {boolean} whether a license is required
 */
export function needsLicense(kind) {
  const needDriverLicenseVehicles = ['car', 'truck'];

  return needDriverLicenseVehicles.includes(kind);
}

/**
 * Helps choosing between two options by recommending the one that
 * comes first in dictionary order.
 *
 * @param {string} option1
 * @param {string} option2
 * @returns {string} a sentence of advice which option to choose
 */
export function chooseVehicle(option1, option2) {
  const betterOption = option1 < option2 ? option1 : option2;
  const betterChoiceText = `${betterOption} is clearly the better choice.`;
  
  return betterChoiceText;
}

/**
 * Calculates an estimate for the price of a used vehicle in the dealership
 * based on the original price and the age of the vehicle.
 *
 * @param {number} originalPrice
 * @param {number} age
 * @returns {number} expected resell price in the dealership
 */
export function calculateResellPrice(originalPrice, age) {
  const getDiscountPrice = (discount) => {
    return originalPrice * (1 - discount);
  };
  let resellPrice = originalPrice;
  if (age < 3) {
    resellPrice = getDiscountPrice(0.2);
  } else if (age > 10) {
    resellPrice = getDiscountPrice(0.5);
  } else {
    resellPrice = getDiscountPrice(0.3);
  }

  return resellPrice;
}
