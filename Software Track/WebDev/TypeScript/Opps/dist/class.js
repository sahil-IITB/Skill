class Person {
    name;
    age;
    hobbies;
    // public name:string;
    // protected age:number;
    // /* private */ hobbies:string[];
    constructor(name, age, hobbies) {
        this.name = name;
        this.age = age;
        this.hobbies = hobbies;
        // this.name = name;
        // this.age = age;
        // this.hobbies = hobbies;
    }
    introduce() {
        return `Hi, I am ${this.name} and I am ${this.age} years old. I love ${this.hobbies.join(', ')}.`;
    }
}
class Student extends Person {
    grade;
    constructor(name, age, hobbies, grade) {
        super(name, age, hobbies);
        this.grade = grade;
    }
    introduce() {
        return `${super.introduce()} I am in grade ${this.grade}.`;
    }
}
const person1 = new Person('Sahil', 24, ['Trekking']);
console.log(person1);
// console.log(person1.hobbies);
console.log(person1.introduce());
const student1 = new Student('Sahil', 24, ['Bike Riding'], 10);
console.log(student1);
console.log(student1.introduce());
export {};
// console.log(person1.age);
