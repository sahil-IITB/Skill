let userScore = 0;
let compScore = 0;

const choices = document.querySelectorAll('.options');
const result = document.querySelector("#message");

const user_score = document.querySelector("#your-score");
const comp_score = document.querySelector("#comp-score");

const generateCompChoice = () => {
    let choices = ['rock', 'paper', 'scissor']
    let compChoice = Math.floor(Math.random()*3);
    return choices[compChoice];
}

const drawGame = () => {
    result.innerText = "Draw!!!";
    result.style.backgroundColor = "grey";
}

const showWinner = (userWin, userChoice, compChoice) => {
    if(userWin){
        result.innerText = `You Win ! ${userChoice} beats ${compChoice}`;
        result.style.backgroundColor = "green";
        userScore++;
        user_score.innerText = userScore;
    } else {
        result.innerText = `You Lose ! ${compChoice} beats your ${userChoice}`;
        result.style.backgroundColor = "red";
        compScore++;
        comp_score.innerText = compScore;
    }
}

const playGame = (userChoice) => {
    const compChoice = generateCompChoice();

    if(userChoice === compChoice) drawGame();
    else {
        let userWin = true;
        if(userChoice === 'rock') userWin = compChoice === 'paper' ? false : true;
        if(userChoice === 'paper') userWin = compChoice === 'scissor' ? false : true;
        if(userChoice === 'scissor') userWin = compChoice === 'rock' ? false : true;
        showWinner(userWin, userChoice, compChoice);
    }

}

choices.forEach((choice) => {
    choice.addEventListener('click', () => {
        const userChoice = choice.getAttribute('id');
        playGame(userChoice);
    });
});

