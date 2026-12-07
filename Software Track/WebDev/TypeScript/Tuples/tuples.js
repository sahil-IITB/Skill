"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const displayPerson = (person) => {
    const [name, age, hasDrivingLicense] = person;
    console.log(`Name : ${name} | Age : ${age} | Driving License : ${hasDrivingLicense}`);
};
const person = ['Sahil', 24, true];
displayPerson(person);
//# sourceMappingURL=tuples.js.map