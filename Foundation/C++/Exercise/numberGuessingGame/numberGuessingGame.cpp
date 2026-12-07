#include<iostream>
#include<ctime>

int main() {
    using std::cout;
    using std::endl;
    using std::cin;

    srand(time(0));

    int difficulty, mod;
    do{
        cout << "1 : Easy (1-100) \n 2 : Medium (1-1000) \n 3 : Hard (1-10000) \n Choose a difficulty level (1-3) : ";
        cin >> difficulty;
    }while(difficulty < 0 && difficulty > 3);

    switch(difficulty){
        case 1: mod = 100; break;
        case 2: mod = 1000; break;
        case 3: mod = 10000; break;
        default: cout << "Invalid Difficulty";
    }

    int randomNumber = rand() % mod + 1;
    int guess;
    int tries = 1;

    while(guess != randomNumber){
        cout << "Enter Your Guess : ";
        cin >> guess;

        if(guess == randomNumber){
            cout << "You guessed the correct number in " << tries << " tries.";
            break;
        }
        cout << "Incorrect Guess! Try Again!    ";
        
        if(randomNumber > guess){
            cout << "Number is Higher" << endl;
        }
        else{
            cout << "Number is Lower" << endl;
        }

        tries++;
    }

    return 0;

}