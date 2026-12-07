const employee = {
    calcTax() {
        console.log("tax");
    }
}

const abc = {
    salary : 500,
}

abc.__proto__ = employee;

console.log(abc);


class ToyotaCar {
    constructor (brand){
        this.brand = brand;
    }
    start() {
        console.log("Start");
    }

    stop() {
        console.log("Stop");
    }
}

let toyota = new ToyotaCar('fortuner');

console.log(toyota.brand);