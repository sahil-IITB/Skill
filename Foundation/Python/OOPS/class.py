from cars import Car

car1 = Car("Mustang", 2024, "Red", False)
car2 = Car("Corvette", 2022, "Blue", True)

print(car1.model)
print(car1.year)
print(car1.color)
print(car1.for_sale)
car1.drive()
car1.stop()
car1.describe()

print(car2.model)
print(car2.year)
print(car2.color)
print(car2.for_sale)
car2.drive()
car2.stop()
car2.describe()