class Engine:
    def __init__(self, horsepower):
        self.horsepower = horsepower

class Wheel:
    def __init__(self, size):
        self.size = size

class Car:
    def __init__(self, make, model, horsepower, wheelSize):
        self.make = make
        self.model = model
        self.engine = Engine(horsepower)
        self.wheels = [Wheel(wheelSize) for wheel in range(4)]
    
    def displayCar(self):
        return f"{self.make} | {self.model} | {self.engine.horsepower} hp| {self.wheels[0].size} in"
        
car = Car(make='Ford', model='Mustang', horsepower=500, wheelSize=18)
car2 = Car(make='Porsche', model='911', horsepower=950, wheelSize=22)

print(car.displayCar())
print(car2.displayCar())