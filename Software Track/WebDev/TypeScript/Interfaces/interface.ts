interface Greet {
    name:string;
    age:number;
    location?: string;
}

const greet:Greet = {
    name: "Sahil",
    age: 24,
    location:"Mumbai"
}


console.log(greet);

interface Product{
    name:string;
    price:number;
    quantity:number;
}

const product1:Product = {
    name: "Apple",
    price: 100,
    quantity: 7
}

const totalPrice:(product:Product) => number = (product:Product):number => {
    return product.price * product.quantity;
}

console.log(totalPrice(product1));
