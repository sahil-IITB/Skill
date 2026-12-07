// // CallBacks
// function getData(data, getNextData){
//     setTimeout(() => {
//         console.log(data)
//         if(getNextData) getNextData();
//     }, 2000);
// }

// // CallBack Hell
// getData(1, () => {
//     getData(2, () => {
//         getData(3, () => {
//             getData(4)
//         })
//     })
// })

// Promise
// let promise = new Promise((resolve, reject) => {
//     console.log("I am a promise")
//     resolve(123);
//     reject()
// })

// function getData(data, getNextData){
//     return new Promise((resolve, reject) => {
//         setTimeout(() => {
//             console.log(data)
//             resolve("Success")
//             if(getNextData) getNextData();
//         }, 5000);
//     });
// }

// const getPromise = () =>{
//     return new Promise((resolve, reject) => {
//         console.log("I am a promise");
//         // resolve("Success");
//         reject("error");
//     });
// }

// let promise = getPromise();

// promise.then((res) => {
//     console.log("Promise fulfilled", res)
// })

// promise.catch((err) => {
//     console.log(err)
// })


// function asyncFunction() {
//     return new Promise((resolve, reject) => {
//         setTimeout(() => {
//             console.log("data");
//             resolve("Success");
//         }, 2000);
//     });
// }

// function asyncFunction2() {
//     return new Promise((resolve, reject) => {
//         setTimeout(() => {
//             console.log("data");
//             resolve("Success");
//         }, 2000);
//     });
// }

// let p1 = asyncFunction();
// p1.then((res) => {
//     let p2 = asyncFunction2();
//     p2.then((res) => {
//         console.log(res);
//     })
// });


// Promise Chain
// getData(1).then((res) => {
//     console.log(res);
//     getData(2).then((res) => {
//         console.log(res);
//         getData(3).then((res) => {
//             console.log(res);
//             getData(4).then(res =>{
//                 console.log(res);
//             })
//         })
//     })
// })


// getData(1).then((res) => {
//     return getData(2);
// }).then((res) => {
//     return getData(3);
// });



// Async await

async function hello() {
    console.log("hello");
}


function getData(data, getNextData){
    return new Promise((resolve, reject) => {
        setTimeout(() => {
            console.log(data)
            resolve("Success")
            if(getNextData) getNextData();
        }, 2000);
    });
}

async function callGetData() {
    await getData(1);
    await getData(2);
    await getData(3);
}