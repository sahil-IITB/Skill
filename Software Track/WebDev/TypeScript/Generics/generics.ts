function logAndReturn<T>(value:T): T {
    console.log(value);
    return value;
} 

console.log(logAndReturn<number>(12));
console.log(logAndReturn<string>("ABC"));
console.log(logAndReturn<boolean>(true));


function add(a:number, b:number):number;
function add(a:string, b:string):string;
function add(a:any, b:any):any {
    return a+b;
}

console.log(add(1,2));
console.log(add('ads', 'sad'));

function add2<T,U>(a:T, b:U) {
    console.log(typeof a);
    console.log(typeof b);
    console.log();
    
}

add2<number, string>(11, 'a')