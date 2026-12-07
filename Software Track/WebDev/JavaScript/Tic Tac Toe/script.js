let boxes = document.querySelectorAll(".box");
let resetBtn = document.querySelector("#reset-btn");
let newBtn = document.querySelector("#new-btn");
let msgContainer = document.querySelector(".msg-container")
let msg = document.querySelector("#msg");
let X_Score = document.querySelector("#xScore");
let O_Score = document.querySelector("#oScore");

let turnX = true;
let xScore = 0;
let oScore = 0;
let count = 0;

const winningPatterns = [
    [0, 1, 2], [3, 4, 5], [6, 7, 8],
    [0, 3, 6], [1, 4, 7], [2, 5, 8],
    [0, 4, 8], [2, 4, 6],
];

const scoreUpdate = () => {
    X_Score.innerText = xScore;
    O_Score.innerText = oScore;
}


const showWinner = (winner) => {
    msg.innerText = `Winner is ${winner}`;
    msg.style.color = winner === 'X' ? "red" : "blue";
    msgContainer.classList.remove("hide");
}

const enableBoxes = () => {
    boxes.forEach((box) => {
        box.innerText = "";
        box.disabled = false;
    });
};

const checkWinner = () => {
    for(let pattern of winningPatterns){
        let pos1 = boxes[pattern[0]].innerText;
        let pos2 = boxes[pattern[1]].innerText;
        let pos3 = boxes[pattern[2]].innerText;

        if(pos1 !== "" && pos1 === pos2 && pos2 === pos3){
            console.log("Winner : ", pos1);
            pos1 === 'X' ? xScore++ : oScore++;
            scoreUpdate();
            showWinner(pos1);
            boxes.forEach((box) => box.disabled = true);
            count = 0;
            return;
        }
    }
};

boxes.forEach((box) => {
    box.addEventListener("click", () => {
        box.innerText = turnX ? "X" : "O";
        box.style.color = turnX ? "red" : "blue";
        msg.innerText = turnX ? "X's Turn" : "O's Turn"
        msg.style.color = turnX ? "red" : "blue";

        turnX = !turnX;
        box.disabled = true;
        count++;

        checkWinner();

        if(count == 9){
            msg.innerText = "Draw!!"
            msg.style.color = "grey";
        }
    });
});

const startMsg = () => {
    msg.innerText = "Start Game"
    msg.style.color = "green";
}

resetBtn.addEventListener("click", () => {
    enableBoxes();
    turnX = true;
    
    startMsg();
});

newBtn.addEventListener("click", () => {
    enableBoxes();
    turnX = true;

    xScore = 0;
    oScore = 0;
    scoreUpdate();
    startMsg();
});