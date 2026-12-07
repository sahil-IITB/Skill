class Person {
    name;
    hobbies;
    _age;
    constructor(name, hobbies) {
        this.name = name;
        this.hobbies = hobbies;
    }
    set age(age) {
        if (age > 100 || age < 0) {
            throw new Error('Not a valid age');
        }
        this._age = age;
    }
    get age() {
        if (this._age === undefined)
            throw new Error("Age is not defined");
        return this._age;
    }
    introduce() {
        return `Hi, I am ${this.name} and I am ${this.age} years old. I love ${this.hobbies.join(', ')}.`;
    }
}
const person1 = new Person('Sahil', ['Trekking']);
person1.age = 24;
console.log(person1.introduce());
export {};
