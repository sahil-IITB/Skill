class Rectangle:
    def __init__(self, width, height):
        self._height = height
        self._width = width
    
    @property    
    def width(self):
        return self._width
    
    @width.setter
    def width(self, value):
        if value > 0:
            self._width = value
        else:
            print('Width must be greater than 0')
    
    @width.deleter
    def width(self):
        del self._width
        print('Width has been deleted')
    
    @property
    def height(self):
        return self._height
            
    @height.setter
    def height(self, value):
            if value > 0:
                self._height = value
            else:
                print('Width must be greater than 0')
                
    @height.deleter
    def height(self):
        del self._height
        print('Height has been deleted')

rectangle = Rectangle(4, 5)

print(rectangle.width)
print(rectangle.height)

rectangle.width = -1

del rectangle.width