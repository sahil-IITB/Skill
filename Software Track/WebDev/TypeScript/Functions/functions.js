"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
function greet(message) {
    console.log(message);
}
greet("Good Morning");
const idAllocate = (id) => {
    console.log(id);
};
idAllocate(1);
const isPalindrome = (word) => {
    let palin = word.split("").reverse().join("");
    return palin === word;
};
console.log(isPalindrome("abcba"));
const sum = (nums) => {
    return nums.reduce((curr, prev) => curr + prev);
};
const calculateAverage = (nums) => {
    return sum(nums) / nums.length;
};
console.log(calculateAverage([1, 2, 3, 4, 5]));
const findMaxValue = (nums) => {
    return nums.reduce((curr, prev) => {
        return curr > prev ? curr : prev;
    });
};
console.log(findMaxValue([1, 2, 3, 4, 5]));
const greet2 = (name, id) => {
    console.log(`Welcome from ${name} and your id is ${id}`);
};
greet2("Sahil");
//# sourceMappingURL=functions.js.map