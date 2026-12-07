class Shape:
    def __init__(self, color, isFilled):
        self.color = color
        self.isFilled = isFilled
    
    def describe(self):
        print(f'It is {self.color} and {'filled' if self.isFilled else 'Not filled'}')

class Circle(Shape):
    def __init__(self, radius, color, isFilled):
        super().__init__(color, isFilled)
        self.radius = radius
    
    def describe(self):
        print(f'It is a circle with an area of {3.14 * self.radius * self.radius} cm^2')
        super().describe()

class Square(Shape):
    def __init__(self, side, color, isFilled):
        super().__init__(color, isFilled)
        self.side = side
    
    def describe(self):
        print(f'It is a square with an area of {self.side * self.side} cm^2')
        super().describe()

class Triangle(Shape):
    def __init__(self, width, height, color, isFilled):
        super().__init__(color, isFilled)
        self.width = width
        self.height = height
    
    def describe(self):
        print(f'It is a triangle with an area of {0.5 * self.width * self.height} cm^2')
        super().describe()

circle = Circle(radius=5, color='red', isFilled=True)
square = Square(side=9, color='blue', isFilled=False)
triangle = Triangle(width=5, height=7, color='green', isFilled=True)

print(circle.radius)
print(circle.isFilled)
print(circle.color)
circle.describe()
square.describe()
triangle.describe()