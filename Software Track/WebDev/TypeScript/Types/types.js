"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
let num = 12;
let message = "Hello";
let fName = "Sahil";
let lName = "Patil";
let fullName = fName + " " + lName;
let length = fullName.length;
let compare = fName === lName;
let age = 24;
console.log(num);
console.log(message);
console.log(fullName);
console.log(length);
console.log(fullName.toUpperCase());
console.log(fullName.toLowerCase());
console.log(fullName.substring(0, 10));
console.log(compare);
console.log(`My name is ${fullName} and I am ${age} years old`);
function isEven(num) {
    return num % 2 === 0;
}
if (isEven(2))
    console.log("Even");
else
    console.log("Odd");
function isDivisibleby4And8(num) {
    return num % 8 === 0;
}
if (isDivisibleby4And8(8))
    console.log("yes");
else
    console.log("nos");
let largeNum = 123n;
console.log(largeNum);
let favNum = 123;
favNum = "asdad";
let num2 = 12;
num2 = true;
if (typeof num2 === "number")
    console.log(num2 + 5);
else if (typeof num2 === "boolean")
    console.log(num2);
async function fetchData() {
    const response = await fetch("https://jsonplaceholder.typicode.com/posts/1");
    const data = response.json();
    return data;
}
async function processData() {
    const response = await fetchData();
    if (typeof response === 'object') {
        console.log(response);
    }
    else {
        console.log(typeof response);
    }
}
processData();
//# sourceMappingURL=types.js.map