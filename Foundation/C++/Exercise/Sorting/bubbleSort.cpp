#include<iostream>
using std::cout;
using std::cin;
using std::endl;

void sort(int array[], int size);

int main() {
    int numbers[] = {4, 5, 2, 6, 8, 7, 1, 9, 3, 10};
    int size = sizeof(numbers) / sizeof(numbers[0]);

    sort(numbers, size);

    for(int number : numbers){
        cout << number << "  ";
    }
    cout << endl;

    return 0;
}

void sort(int array[], int size) {
    int temp;
    for(int i = 0; i < size - 1; i++) {
        for(int j = i; j < size; j++) {
            if(array[j] < array[i]){
                temp = array[j];
                array[j] = array[i];
                array[i] = temp;
            }
        }
    }
}