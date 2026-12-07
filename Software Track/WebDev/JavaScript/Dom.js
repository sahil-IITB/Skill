let el = document.getElementById("ids");
// console.log(el);

let elClass = document.getElementsByClassName("cl");
// console.log(elClass);

let tag = document.getElementsByTagName("p")
// console.log(tag);

let qid = document.querySelector('.cl');
// console.log(qid)

let qaid = document.querySelectorAll('p')
// console.log(qaid);

// console.log(el.innerHTML);
console.log(document.querySelector("div").children);
console.log(document.querySelector("div").innerText);
console.log(document.querySelector("div").innerHTML);


let div = document.querySelector(".box");

console.log(div.getAttribute("class"))
console.log(div.setAttribute("class", "square"));

div.style.backgroundColor = "teal";
div.style.color = "purple"

let newBtn = document.createElement("button");
newBtn.innerText = "Click Me";

div.append(newBtn)
div.prepend(newBtn)
div.before(newBtn)
div.after(newBtn)
div.remove()