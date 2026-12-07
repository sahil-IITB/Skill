class Book:
    def __init__(self, title, author, numPages):
        self.title = title
        self.author = author
        self.numPages = numPages
    
    def __str__(self):
        return f"{self.title} by {self.author}"
    
    def __eq__(self, value):
        return (self.title == value.title) and (self.author == value.author) and (self.numPages == value.numPages)

    def __lt__(self, other):
        return self.numPages < other.numPages
    
    def __gt__(self, other):
        return self.numPages > other.numPages
    
    def __add__(self, other):
        return self.numPages + other.numPages
    
    def __contains__(self, item):
        return item in self.title or item in self.author
    
    def __getitem__(self, key):
        if key == 'title':
            return self.title
        if key == 'author':
            return self.author
        if key == 'numPages':
            return self.numPages
        return None

book1 = Book('ABC', 'lama', 245)
book2 = Book('XYZ', 'blaze', 521)
book3 = Book('POR', 'flama', 124)
book4 = Book('ABC', 'lama', 245)

print(book1)
print(book2)
print(book3)

print(book1 == book2)
print(book1 == book4)
print('==============================')

print(book1 < book2)
print('==============================')
print(book3 > book4)
print('==============================')
print(book2 + book3)
print('==============================')
print('ABC' in book1)
print('iaefds' in book1)
print('==============================')
print(book1['title'])
print(book1['numPages'])
print(book1['kjasd'])