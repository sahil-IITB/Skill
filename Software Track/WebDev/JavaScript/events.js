let btn = document.querySelector("#btn1");

btn.onclick = (event) => {
    console.log("Button 1 was clicked");
    console.log(event.target.value);
}

btn.addEventListener("dblclick", (event) => {
    console.log(event.target.value);
})