// console.log('Hello Wrold');
const btn = document.querySelector('.clickMe');
if (!btn) throw new Error('Could not find the .clickMe button.');
let isGreen = false;
btn.addEventListener('click', ()=>{
    isGreen = !isGreen;
    document.body.style.backgroundColor = isGreen ? 'green' : 'white';
});

//# sourceMappingURL=__Project 2.377278e2.js.map
