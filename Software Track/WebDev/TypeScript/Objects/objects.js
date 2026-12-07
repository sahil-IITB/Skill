"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var Roles;
(function (Roles) {
    Roles["teacher"] = "teacher";
    Roles["student"] = "student";
})(Roles || (Roles = {}));
const person = {
    name: "Sahil",
    age: 24,
    isStudent: true,
    address: {
        city: "Pune",
        country: "India"
    },
    greet() {
        return `I am from ${this.address.country}`;
    },
    role: Roles.student
};
const introduction = (student) => {
    const { name, age } = student;
    return `Welcome my name is ${name} and I am ${age} years old.`;
};
console.log(introduction(person));
console.log(person.greet());
console.log(person);
console.log(person.address.city);
//# sourceMappingURL=objects.js.map