const inputValue:(value:string | number) => string | number = (value:string | number):string | number => {
    if(typeof value === 'number') return value * 2;
    if(typeof value === 'string') return value.toUpperCase();
    throw new Error('Invalid Input');
}
console.log(
    inputValue(1)
);
console.log(
    inputValue("asd")
);


const formatValue:(value:string | boolean | number) => string = (value:string | boolean | number):string => {
    if(typeof value === 'number') return `$${value.toPrecision(2)}`
    if(typeof value === 'string') return value[0]?.toUpperCase() + value.slice(1);
    if(typeof value === 'boolean') return value ? 'Yes' : 'No';
    throw new Error('Invalid input');
}
console.log(formatValue(1.21312));
console.log(formatValue("sahil"));
console.log(formatValue(true));