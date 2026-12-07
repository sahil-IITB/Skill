class Person {
    private _age:number | undefined;
    constructor(public name:string, protected hobbies:string[]){
        
    }

    public set age(age:number){
        if(age > 100 || age < 0){
            throw new Error('Not a valid age');
        }

        this._age = age;
    }

    public get age(){
        if(this._age === undefined) throw new Error("Age is not defined");
        return this._age;
    }

    introduce():string{
        return `Hi, I am ${this.name} and I am ${this.age} years old. I love ${this.hobbies.join(', ')}.`
    }
}


const person1:Person = new Person('Sahil', ['Trekking'])
person1.age = 24;
console.log(person1.introduce());