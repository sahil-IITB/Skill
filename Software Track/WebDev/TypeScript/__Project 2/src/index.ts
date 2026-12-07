// console.log('Hello Wrold');


const btn = document.querySelector<HTMLButtonElement>('.clickMe');

if (!btn) {
    throw new Error('Could not find the .clickMe button.');
}

let isGreen = false;

btn.addEventListener('click', (): void => {
    isGreen = !isGreen;
    document.body.style.backgroundColor = isGreen ? 'green' : 'white';
});

