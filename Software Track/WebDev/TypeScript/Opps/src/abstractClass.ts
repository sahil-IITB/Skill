abstract class Shape{
    constructor(
        protected color:string
    ){}

    abstract calculateArea():number;
    abstract displayArea():void;
}

class Circle extends Shape{
    constructor(protected color:string, protected radius:number){
        super(color);
    }

    public calculateArea(){
        return Math.PI * this.radius * this.radius;
    }
    public displayArea():void {
        console.log(`This is a ${this.color} circle an its radius is ${this.radius}. Area is ${this.calculateArea()}`);
    }
}

class Square extends Shape{
    constructor(protected color:string, protected side:number){
        super(color);
    }

    public calculateArea(){
        return this.side * this.side;
    }
    public displayArea():void {
        console.log(`This is a ${this.color} circle an its radius is ${this.side}. Area is ${this.calculateArea()}`);
    }
}

const circle = new Circle("red", 2)
console.log(circle.calculateArea());

const square = new Square("red", 4);
console.log(square.calculateArea());
