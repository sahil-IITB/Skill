class Person {
    // public name:string;
    // protected age:number;
    // /* private */ hobbies:string[];

    constructor(public name:string, public age:number, protected hobbies:string[]){
        // this.name = name;
        // this.age = age;
        // this.hobbies = hobbies;
    }

    introduce():string{
        return `Hi, I am ${this.name} and I am ${this.age} years old. I love ${this.hobbies.join(', ')}.`
    }
}

class Student extends Person {
    constructor(name:string, age:number, hobbies:string[], public grade:number){
        super(name, age, hobbies);
    }

    introduce():string{
        return `${super.introduce()} I am in grade ${this.grade}.`
    }
}


const person1:Person = new Person('Sahil', 24, ['Trekking'])
console.log(person1);
// console.log(person1.hobbies);

console.log(person1.introduce());


const student1:Student = new Student('Sahil', 24, ['Bike Riding'], 10);
console.log(student1);
console.log(student1.introduce());


// console.log(person1.age);
