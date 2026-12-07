const num:number[] = [1,2,3,4,5];

const num2:number[] = new Array(1,2,3,4,5);

const num3:number[] = Array.of(1,2,3,4);

console.log(num);
console.log(num2);
console.log(num3);

console.log(num[2]);
console.log(num.length);


const fruits:string[] = ["banana", "apple", "mango"];
const updatedFruits = fruits.push("papaya");

console.log(updatedFruits + " | " + fruits);

const removeElement = fruits.pop();
console.log(removeElement + " | " + fruits);

fruits.unshift("kiwi");
console.log(fruits);

fruits.shift();
console.log(fruits);

for(let i = 0; i < fruits.length; i++){
    console.log(fruits[i]);
}

for(let fruit in fruits){
    console.log(fruit);
}

for(let fruit of fruits){
    console.log(fruit);
}

fruits.forEach(fruit => {
    console.log(fruit);
});

let newNum = num.map((val:number) => val * 2)
console.log(newNum);

let numberToString = num.map((val:number) => val.toString());
console.log(numberToString);

let filterNums = num.filter((val:number) => val >= 3)
console.log(filterNums);

let evenNums = num.filter((val:number) => val % 2 === 0);
console.log(evenNums);

let capsFruits = fruits.map((fruit) => fruit.toUpperCase())
console.log(capsFruits);

let squaredNums = num.map((num) => num **2)
console.log(squaredNums);
