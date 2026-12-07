for(let i = 0; i < 5; i++){
    console.log(i);
}
let i = 1
while(i<3){
    console.log(i)
    i++;
}

do{
    console.log(i);
    i++;
}while(i<5)


let str = "palled";

for(let s of str){
    console.log(s);
}

let student = {
    name: "Sahil",
    age: 24,
    class : 10,
    gpa : 9.4,
    isPass : true
}

for(let key in student){
    console.log(key, " ", student[key]);
}