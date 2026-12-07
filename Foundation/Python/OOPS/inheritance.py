class Animal:
    def __init__(self, name, isAlive=True):
        self.name = name
        self.isAlive = isAlive
    
    def eat(self):
        print(f"{self.name} is eating")
    
    def sleep(self):
        print(f"{self.name} is sleeping")
        
class Dog(Animal):
    def speak(self):
        print("Woff")

class Cat(Animal):
    def speak(self):
        print("Meow")

class Mouse(Animal):
    def speak(self):
        print("Squeek")

dog = Dog("Scooby")
cat = Cat("Garfield")
mouse = Mouse("Mickey")

print(dog.name)
print(dog.isAlive)
dog.eat()
dog.sleep()
dog.speak()

print(cat.name)
print(cat.isAlive)
cat.eat()
cat.sleep()
cat.speak()

print(mouse.name)
print(mouse.isAlive)
mouse.eat()
mouse.sleep()
mouse.speak()