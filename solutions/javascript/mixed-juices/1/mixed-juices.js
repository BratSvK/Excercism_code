// @ts-check
//
// The line above enables type checking for this file. Various IDEs interpret
// the @ts-check directive. It will give you helpful autocompletion when
// implementing this exercise.

/**
 * Determines how long it takes to prepare a certain juice.
 *
 * @param {string} name
 * @returns {number} time in minutes
 */
export function timeToMixJuice(name) {
  const preparationTimes =  {
    'Pure Strawberry Joy': 0.5,
    'Energizer': 1.5,
    'Green Garden': 1.5,
    'Tropical Island': 3,
    'All or Nothing': 5,
  }

  return preparationTimes[name] ?? 2.5;
}

/**
 * Calculates the number of limes that need to be cut
 * to reach a certain supply.
 *
 * @param {number} wedgesNeeded
 * @param {string[]} limes
 * @returns {number} number of limes cut
 */
export function limesToCut(wedgesNeeded, limes) {
  const recipeWedges =  {
    'small': 6,
    'medium': 8,
    'large': 10
  };
  let wedges = 0;
  let limesToCut = 0;
  if (wedgesNeeded === 0)
    return 0;
  
  while(wedges <= wedgesNeeded && limes.length > 0) {
    const prepareLime = limes.shift();
    wedges += recipeWedges[prepareLime];
    limesToCut += 1;
  }

  return limesToCut;
}

/**
 * Determines which juices still need to be prepared after the end of the shift.
 *
 * @param {number} timeLeft
 * @param {string[]} orders
 * @returns {string[]} remaining orders after the time is up
 */
export function remainingOrders(timeLeft, orders) {
  do {
    const order = orders.shift();
    timeLeft -= timeToMixJuice(order);
  } while (timeLeft > 0);
  
  return orders;
}
