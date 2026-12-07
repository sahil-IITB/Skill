
let companies = ["Bloomberg", "Microsoft", "Uber", "Google", "IBM", "Netflix"]

function printArray(arr) {console.log(arr);}

companies.shift();
printArray(companies);

companies.splice(2,1,"OLA");
printArray(companies);

companies.push("Amazon");
printArray(companies);