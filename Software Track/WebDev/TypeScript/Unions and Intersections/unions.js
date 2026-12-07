"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const inputValue = (value) => {
    if (typeof value === 'number')
        return value * 2;
    if (typeof value === 'string')
        return value.toUpperCase();
    throw new Error('Invalid Input');
};
console.log(inputValue(1));
console.log(inputValue("asd"));
//# sourceMappingURL=unions.js.map