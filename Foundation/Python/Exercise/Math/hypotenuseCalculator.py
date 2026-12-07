from math import sqrt

a = float(input("Enter the length of side a: "))
b = float(input("Enter the length of side b: "))
hypotenuse = sqrt(a**2 + b**2)
print(f"The length of the hypotenuse is: {round(hypotenuse, 2)}")