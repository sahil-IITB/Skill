enum Roles{
    teacher = "teacher",
    student = "student"
}

type Person = {
    name:string,
    age:number,
    isStudent:boolean,
    address:{
        city:string,
        country:string
    }
    gender?: string,
    greet:() => string,
    role: Roles;
}


const person:Person = {
    name: "Sahil",
    age: 24,
    isStudent: true,
    address : {
        city: "Pune",
        country: "India"
    },
    greet() {
        return `I am from ${this.address.country}`;
    },
    role: Roles.student
}

const introduction:(student:Person) => string = (student:Person) => {
    const {name, age} = student;
    return `Welcome my name is ${name} and I am ${age} years old.`;
}

console.log(introduction(person));
console.log(person.greet());


console.log(person);

console.log(person.address.city);

