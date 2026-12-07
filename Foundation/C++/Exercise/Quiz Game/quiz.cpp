#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

int main() {
    string questions[] = {
    "What is the largest ocean on Earth?",
    "Which planet is known as the Red Planet?",
    "Who painted the Mona Lisa?",
    "Which is the tallest animal in the world?",
    "What is the currency of the United Kingdom?"
    };

    string options [][4] = {
        {"A. Atlantic Ocean", "B. Indian Ocean", "C. Pacific Ocean", "D. Arctic Ocean"},
        {"A. Venus", "B. Mars", "C. Jupiter", "D. Saturn"},
        {"A. Vincent van Gogh", "B. Claude Monet", "C. Pablo Picasso", "D. Leonardo da Vinci"},
        {"A. Elephant", "B. Giraffe", "C. Hippopotamus", "D. Zebra"},
        {"A. Dollar", "B. Euro", "C. Yen", "D. Pound Sterling"}
    };

    char answers[] = {'C', 'B', 'D', 'B', 'D'};

    int size = sizeof(questions) / sizeof(questions[0]);
    char guess;
    int score = 0;

    for(int i = 0; i < size; i++){
        cout << "--------------------------------------" << endl;
        cout << questions[i] << endl;
        cout << "--------------------------------------" << endl;

        for(int j = 0; j < 4; j++){
            cout << options[i][j] << "  ";
        }
        cout << endl;

        cout << "Enter Your Option : ";
        cin >> guess;

        if(toupper(guess) == answers[i]){
            cout << "Correct Answer !" << endl;;
            score++;
        }
        else {
            cout << "Wrong answer! Correct answer was " << answers[i] << endl;
        }
    }

    cout << "*****************************" << endl;
    cout << "           Results           " << endl;
    cout << "*****************************" << endl;
    cout << "Correct guess : " << score << endl;
    cout << "# of questions : " << size << endl;
    cout << "Score : " << score << endl;

    return 0;
}