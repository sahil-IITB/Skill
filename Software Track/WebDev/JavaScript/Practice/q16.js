let divs = document.querySelectorAll(".box");


console.log(divs);
divs.forEach(element => {
    element.innerText += " this is div";
});