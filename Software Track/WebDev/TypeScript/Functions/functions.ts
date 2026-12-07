function greet(message:string):void{
    console.log(message);
}

greet("Good Morning");

const idAllocate = (id:number) => {
    console.log(id);
}

idAllocate(1);


const isPalindrome = (word:string):boolean => {
    let palin = word.split("").reverse().join("");
    return palin === word;
}

console.log(isPalindrome("abcba"));

const sum = (nums:Array<number>):number => {
    return nums.reduce((curr:number, prev:number) => curr + prev)
}
const calculateAverage = (nums:Array<number>):number => {
    return sum(nums) / nums.length;
}

console.log(calculateAverage([1,2,3,4,5]));

const findMaxValue = (nums:Array<number>) => {
    return nums.reduce((curr:number, prev:number) => {
                            return curr > prev ? curr : prev
                        })
}

console.log(
findMaxValue([1,2,3,4,5]));


const greet2 = (name:string, id?:number) => {
    console.log(`Welcome from ${name} and your id is ${id}`);
}

greet2("Sahil");
