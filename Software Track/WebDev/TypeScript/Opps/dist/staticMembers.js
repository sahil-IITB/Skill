// class Person{
//     constructor(public name:string){}
// }
// const p1:Person = new Person('Sahil');
class MathOperations {
    static PI = Math.PI;
    static add(a, b) { return a + b; }
    static sub(a, b) { return a - b; }
}
console.log(MathOperations.PI);
console.log(MathOperations.add(1, 2));
console.log(MathOperations.sub(2, 1));
export {};
