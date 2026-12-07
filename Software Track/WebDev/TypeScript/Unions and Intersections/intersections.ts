type Person = {
    name:string;
    age:number;
}
type Employee = {
    emp_id:number;
    department:string;
}

type EmployeeDetails = Person & Employee;


const employee:EmployeeDetails = {
    name:"Sahil",
    age:24,
    emp_id:101,
    department:"SDE"
}

console.log(employee);


type User = {
    name:string,
    age:number
}

type MyLocation = {
    city:string,
    state:string,
    country:string
}

const user:User = {
    name:"Sahil",
    age:24
}

const location:MyLocation = {
    city:"Mumbai",
    state:"Maharashtra",
    country:"India"
}

const createUserProfile:(user:User, location:MyLocation) => User & MyLocation = (user:User, location:MyLocation):User & MyLocation => {
    console.log(`User Name : ${user.name} | City : ${location.city}`);
    return {...user, ...location}
}

console.log(
    createUserProfile(user, location)
);
