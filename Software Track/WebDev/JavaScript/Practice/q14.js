let n = prompt("Enter a number : ");

let arr = [];

for(let i = 1; i <= n; i++) arr.push(i);

let sum = arr.reduce((res, curr) => res + curr);
console.log(sum);

let product = arr.reduce((prev, curr) => prev*curr);
console.log(product);