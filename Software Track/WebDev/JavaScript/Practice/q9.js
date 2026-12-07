let prices = [233, 843, 994, 323];

let discount = 0.1;

for(let i = 0; i < prices.length; i++){
    prices[i] -= prices[i]*discount;
}

console.log(prices);

