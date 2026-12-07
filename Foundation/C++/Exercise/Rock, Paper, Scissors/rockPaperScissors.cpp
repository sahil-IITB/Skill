#include<iostream>
#include<ctime>
#include<vector>

using std::cout;
using std::cin;
using std::endl;
using std::string;

string helper(char choice);
char getCompChoice();
void showChoice(char userChoice, char compChoice);
int chooseWinner(char userChoice, char compChoice);
void showScore(int userScore, int compScore);

int main() {
    int userScore = 0;
    int compScore = 0;
    char userChoice;
    bool isPlaying = true;
    char play;

    do{
        cout << "~~~~~~~~~~~~~~~~~~" << endl;
        cout << "Rock Paper Scissor" << endl;
        cout << "~~~~~~~~~~~~~~~~~~" << endl;
        
        while(true){
            cout << "Choose\n1.Rock(r)\n2.Paper(p)\n3.Scissor(s)\n";
            cin >> userChoice;
        
            if(userChoice == 'r' || userChoice == 'p' || userChoice == 's') {
                break;
            }
            else {
                cout << "Enter a valid choice!!" << endl;
                continue;
            }
        }
        
        char compChoice = getCompChoice();
        showChoice(userChoice, compChoice);
        int score = chooseWinner(userChoice, compChoice);
    
        if(score == 1){
            userScore++;
        }
        else if(score == -1){
            compScore++;
        }

        showScore(userScore, compScore);

        cout << "Do you want to quit (q) : ";
        cin >> play;
        if(play == 'q'){
            isPlaying = false;
        }
    }while(isPlaying);

    cout << "Thank You for Playing!" << endl;
    cout << "Final Score" << endl;
    showScore(userScore, compScore);

    return 0;
}

char getCompChoice() {
    srand(time(0));

    int compChoice = rand() % 3 + 1;

    switch(compChoice){
        case 1: return 'r';
        case 2: return 'p';
        case 3: return 's';
        default: return NULL;
    }
}

void showChoice(char userChoice, char compChoice) {
    cout << "Your Choice : " << helper(userChoice) << endl;
    cout << "Computer Choice : " << helper(compChoice) << endl;
}

int chooseWinner(char userChoice, char compChoice) {
    if(userChoice == compChoice) {
        cout << "Its a Draw" << endl;
        return 0;
    }
    else if(
        (userChoice == 'r' && compChoice == 's') ||
        (userChoice == 'p' && compChoice == 'r') ||
        (userChoice == 's' && compChoice == 'p')
    ){
        cout << "You Win!" << endl;
        return 1;
    }
    else if(
        (userChoice == 'r' && compChoice == 'p') ||
        (userChoice == 'p' && compChoice == 's') ||
        (userChoice == 's' && compChoice == 'r')
    ){
        cout << "You Lost!" << endl;
        return -1;
    }
    else{
        return NULL;
    }
}

void showScore(int userScore, int compScore) {
    cout << "You : " << userScore << endl;
    cout << "Comp : " << compScore << endl;
}

string helper(char choice){
    switch(choice) {
        case 'r': return "Rock";
        case 'p': return "Paper";
        case 's': return "Scissor";
        default: return NULL;
    }
}