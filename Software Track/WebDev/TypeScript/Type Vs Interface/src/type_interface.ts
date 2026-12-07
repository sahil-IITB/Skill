// type Stud = {
//     name:string,
//     age:number
// }

// type StudAddr = {
//     city:string,
//     state:string
// }

// type Data = Stud & StudAddr;

// const BioData:Data = {
//     name: 'Sahil',
//     age: 24,
//     city:'Mumbai',
//     state:'Maharashtra'
// }

// console.log(BioData);


interface Stud {
    name:string,
    age:number
}

interface StudAddr {
    city:string,
    state:string
}


interface Data extends Stud, StudAddr{};

class BioData implements Data {
    constructor(
        public name:string,
        public age:number,
        public city:string,
        public state:string
    ){}
}

console.log(BioData);
