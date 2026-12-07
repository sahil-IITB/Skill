let btn = document.querySelector("#btn");

let body = document.querySelector("body");

const changeTheme = () => {
    body.setAttribute("class", body.getAttribute("class") === "light" ? "dark" : "light");
}

btn.addEventListener("click", changeTheme);