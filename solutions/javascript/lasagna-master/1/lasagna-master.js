/// <reference path="./global.d.ts" />
// @ts-check

/**
 * Implement the functions needed to solve the exercise here.
 * Do not forget to export them so they are available for the
 * tests. Here an example of the syntax as reminder:
 *
 * export function yourFunction(...) {
 *   ...
 * }
 */


export function cookingStatus(time) {
  if (time === null || time === undefined) {
    return 'You forgot to set the timer.';
  }

  return time === 0 ? 'Lasagna is done.' : 'Not done, please wait.';
}


export function preparationTime(layers, preparationTime = 2) {
  return layers.length * preparationTime;
}


export function quantities(layers) {
  const getQuantitiesNoodlesAndSouce = (layers) => {
    let noodles = 0;
    let sauce = 0;
    for(const layer of layers) {
      if (layer === 'noodles') {
        noodles += 50;
      } else if (layer === 'sauce') {
        sauce += 0.2;
      }
    }

    return { noodles: noodles, sauce: sauce};
  }

  return getQuantitiesNoodlesAndSouce(layers); 
}

export function addSecretIngredient(friendList, myList) {
  const ingredientToAdd = friendList[friendList.length - 1];
  myList.push(ingredientToAdd);
}


export function scaleRecipe(recipe, portions) {
 const newRecipe = {...recipe};
  for (const prop in newRecipe) {
    newRecipe[prop] = (newRecipe[prop] / 2) * portions;
  }
  
  return newRecipe;
}
