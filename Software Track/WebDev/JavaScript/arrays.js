let marks = [123,123,123,123];
let marks2 = [12,12,12]


console.log(typeof marks);
console.log(marks.length);


for(let mark of marks) console.log(mark);
for(let mark in marks) console.log(mark);

marks.push(12);
console.log(marks);
marks.pop()
console.log(marks);

console.log(marks.toString());

console.log(marks.concat(marks2));

marks.unshift(12);
console.log(marks);

marks.shift();
console.log(marks);

console.log(marks.slice(1,));
let arr = [1,2,3,4,5,6]
arr.splice(2,2,10,10)
console.log(arr);