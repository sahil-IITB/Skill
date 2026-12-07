class Shape {
    color;
    constructor(color) {
        this.color = color;
    }
}
class Circle extends Shape {
    color;
    radius;
    constructor(color, radius) {
        super(color);
        this.color = color;
        this.radius = radius;
    }
    calculateArea() {
        return Math.PI * this.radius * this.radius;
    }
    displayArea() {
        console.log(`This is a ${this.color} circle an its radius is ${this.radius}. Area is ${this.calculateArea()}`);
    }
}
class Square extends Shape {
    color;
    side;
    constructor(color, side) {
        super(color);
        this.color = color;
        this.side = side;
    }
    calculateArea() {
        return this.side * this.side;
    }
    displayArea() {
        console.log(`This is a ${this.color} circle an its radius is ${this.side}. Area is ${this.calculateArea()}`);
    }
}
const circle = new Circle("red", 2);
console.log(circle.calculateArea());
const square = new Square("red", 4);
console.log(square.calculateArea());
export {};
