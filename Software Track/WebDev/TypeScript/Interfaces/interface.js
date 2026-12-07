"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const greet = {
    name: "Sahil",
    age: 24,
    location: "Mumbai"
};
console.log(greet);
const product1 = {
    name: "Apple",
    price: 100,
    quantity: 7
};
const totalPrice = (product) => {
    return product.price * product.quantity;
};
console.log(totalPrice(product1));
//# sourceMappingURL=interface.js.map