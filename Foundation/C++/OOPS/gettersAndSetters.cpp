#include<iostream>
using std::cout;
using std::cin;
using std::endl;
using std::string;

class Stove{
    private:
        int temperature = 0;
    public:
        void setTemperature(int temperature){
            if(temperature < 0){
                this->temperature = 0;
            }
            else if(temperature > 10){
                this->temperature = 10;
            }
            else{
                this->temperature = temperature;
            }
        }
        int getTemperature(){
            return temperature;
        }
};

int main() {
    Stove stove1;
    // stove1.temperature = 350;
    stove1.setTemperature(350);

    cout << "Stove 1 Temperature: " << stove1.getTemperature() << endl;

    return 0;
}