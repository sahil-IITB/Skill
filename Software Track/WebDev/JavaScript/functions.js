function print(message){
    console.log(message)
}

print("Hello");

const sum = (a, b) => {return a+b}

print(sum(1,2));


let arr = [1,2,3,4,5]

arr.forEach(function print(val) {
    console.log(val);
})

arr.forEach((val) => console.log(val));

let newArr = arr.map((val) => val**2)
print(newArr);

let evenArr = arr.filter((val) => val%2 === 0);
print(evenArr);

let sumArr = arr.reduce((res, cur) => res + cur)
print(sumArr);