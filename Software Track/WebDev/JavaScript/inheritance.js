class Parent {
    constructor (name) {
        this.name = name;
    }

    hello () {
        console.log("Hello");
    }
}

class Child extends Parent {
    constructor (name, role){
        super(name);
        this.role = role;
    }
}

let obj = new Child("sahil", "SDE");

console.log(obj.name)
console.log(obj.role)