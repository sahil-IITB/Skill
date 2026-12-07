from abc import ABC, abstractmethod

class Shape:
    @abstractmethod
    def area(self):
        pass

class Circle(Shape):
    def __init__(self, radius):
        self.radius = radius
    
    def area(self):
        return 3.14 * self.radius * self.radius

class Square(Shape):
    def __init__(self, side):
        self.side = side
        
    def area(self):
        return self.side ** 2

class Triangle(Shape):
    def __init__(self, base, height):
        self.base = base
        self.height = height
        
    def area(self):
        return 0.5 * self.height * self.base

class Pizza(Circle):
    def __init__(self, topping, radius):
        self.topping = topping
        super().__init__(radius)

shapes = [Circle(5), Square(4), Triangle(6, 7), Pizza('Peporroni', 15)]

for shape in shapes:
    print(shape.area())
    
    
# =======================================================================

class Animal:
    alive = True
    
class Dog(Animal):
    def speak(self):
        print('WOOF!')

class Cat(Animal):
    def speak(self):
        print('MEOW!')
        
class Car:
    def speak(self):
        print('Horn!')

animals = [Dog(), Cat(), Car()]

for animal in animals:
    animal.speak()