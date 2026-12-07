#include<iostream>

using std::cout;
using std::endl;
using std::min;

void pattern1(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j < n; j++){
            cout << "*";
        }
        cout << endl;
    }
}

void pattern2(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j <= i; j++){
            cout << "*";
        }
        cout << endl;
    }
}

void pattern3(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j <= i; j++){
            cout << j+1;
        }
        cout << endl;
    }
}

void pattern4(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j <= i; j++){
            cout << i+1;
        }
        cout << endl;
    }
}

void pattern5(int n){
    for(int i = 0; i < n; i++){
        for(int j = n - i - 1; j >= 0; j--){
            cout << "*";
        }
        cout << endl;
    }
}

void pattern6(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j < n - i; j++){
            cout << j + 1;
        }
        cout << endl;
    }
}

void pattern7(int n){
    for(int i = 0; i < n; i++){
        // Spaces
        for(int j = 0; j < n-i-1; j++){
            cout << " ";
        }

        // left pyramid
        for(int j = 0; j <= i; j++){
            cout << "*";
        }

        // right Pyramid
        for(int j = 0; j < i; j++){
            cout << "*";
        }

        cout << endl;
    }
}

void pattern8(int n){
    for(int i = 0; i < n; i++){
        // spaces
        for(int j = 0; j < i; j++){
            cout << " ";
        }

        // left pyramid
        for(int j = 0; j < n-i; j++){
            cout << "*";
        }

        // right pyramid
        for(int j = 0; j < n-i-1; j++){
            cout << "*";
        }

        cout << endl;
    }
}

void pattern9(int n){
    pattern7(n);
    pattern8(n);
}

void pattern10(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j <= i; j++){
            cout << "*";
        }
        cout << endl;
    }
    for(int i = 0; i < n-1; i++){
        for(int j = 0; j < n-i-1; j++){
            cout << "*";
        }
        cout << endl;
    }
}

void pattern11(int n){
    int temp;
    for(int i = 0; i < n; i++){
        temp = (i+1)%2;
        for(int j = 0; j <= i; j++){
            cout << temp;
            temp = 1 - temp; 
        }
        cout << endl;
    }
}

void pattern12(int n){
    for(int i = 0; i < n; i++){
        // left triangle
        for(int j = 0; j <= i; j++){
            cout << j+1;
        }

        // Left Spaces
        for(int j = 0; j < n-i-1; j++){
            cout << "  ";
        }

        // Right triangle
        for(int j = i; j >= 0; j--){
            cout << j+1;
        }

        cout << endl;
    }
}

void pattern13(int n){
    int count = 1;
    for(int i = 0; i < n; i++){
        for(int j = 0; j <=i; j++){
            cout << count++ << " ";
        }
        cout << endl;
    }
}

void pattern14(int n){
    for(char i = 'A'; i < 'A'+n; i++){
        for(char j = 'A'; j <= i; j++){
            cout << j;
        }
        cout << endl;
    }
}

void pattern15(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j < n-i; j++){
            cout << char('A' + j);
        }
        cout << endl;
    }
}

void pattern16(int n){
    for(int i = 0; i < + n; i++){
        for(int j = 0; j <= i; j++){
            cout << char('A' + i);
        }
        cout << endl;
    }
}

void pattern17(int n){
    for(int i = 0; i < n; i++){
        // spaces
        for(int j = 0; j < n-i-1; j++){
            cout << " ";
        }

        // left triangle
        for(int j = 0; j <= i; j++){
            cout << char('A' + j);
        }

        // right triangle
        for(int j = 0; j < i; j++){
            cout << char('A' + j);
        }

        cout << endl;
    }
}

void pattern18(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j <= i; j++){
            cout << char('A' + n-j-1);
        }
        cout << endl;
    }
}

void pattern19(int n){
    // TOP
    for(int i = 0; i < n; i++){
        // left stars
        for(int j = 0; j < n-i; j++){
            cout << "*";
        }

        // spaces
        for(int j = 0; j < i; j++){
            cout << "  ";
        }

        // right stars
        for(int j = 0; j < n-i; j++){
            cout << "*";
        }

        cout << endl;
    }

    // Bottom
    for(int i = 0; i < n; i++){
        // left stars
        for(int j = 0; j <= i; j++){
            cout << "*";
        }

        // spaces
        for(int j = 0; j < n-i-1; j++){
            cout << "  ";
        }

        // Right Stars
        for(int j = 0; j <=i; j++){
            cout << "*";
        }

        cout << endl;
    }
}

void pattern20(int n){
    // top
    for(int i = 0; i < n; i++){
        // left stars
        for(int j = 0; j <= i; j++){
            cout << "*";
        }

        // spaces
        for(int j = 0; j < n-i-1; j++){
            cout << "  ";
        }

        // right stars
        for(int j = 0; j <= i; j++){
            cout << "*";
        }

        cout << endl;
    }

    // bottom
    for(int i = 0; i < n-1; i++){
        // left stars
        for(int j = 0; j < n-i-1; j++){
            cout << "*";
        }

        // spaces
        for(int j = 0; j <= i; j++){
            cout << "  ";
        }

        for(int j = 0; j < n-i-1; j++){
            cout << "*";
        }

        cout << endl;
    }
}

void pattern21(int n){
    for(int i = 0; i < n; i++){
        for(int j = 0; j < n; j++){
            if(i == 0 || i == n-1 || j == 0 || j == n-1) {
                cout << "*";
            } else {
                cout << " ";
            }
        }
        cout << endl;
    }
}

void pattern22(int n){
    int top, bottom, left, right, val;
    for(int i = 0; i < 2*n-1; i++){
        for(int j = 0; j < 2*n-1; j++){
            top = i;
            left = j;
            bottom = 2*n-i-2;
            right = 2*n-j-2;
            val = min(min(top, bottom), min(left, right));
            cout << n - val;
        }
        cout << endl;
    }
}

int main(){
    int n = 5;
    // pattern1(n);
    // pattern2(n);
    // pattern3(n);
    // pattern4(n);
    // pattern5(n);
    // pattern6(n);
    // pattern7(n);
    // pattern8(n);
    // pattern9(n);
    // pattern10(n);
    // pattern11(n);
    // pattern12(n);
    // pattern13(n);
    // pattern14(n);
    // pattern15(n);
    // pattern16(n);
    // pattern17(n);
    // pattern18(n);
    // pattern19(n);
    // pattern20(n);
    // pattern21(n);
    pattern22(n);
    
    return 0;
}