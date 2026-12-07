randomNum = Math.floor(Math.random() * 1000);
let guess;
do{
    guess = Number(prompt("Guess the number : "));
    if(guess === randomNum) break;
    
    if(guess < randomNum) alert('Number is larger than your guess');
    else alert  ('Number is smaller than your guess');
} while(true);