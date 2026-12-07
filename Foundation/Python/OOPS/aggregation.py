class Library:
    def __init__(self, name):
        self.name = name
        self.books = []
        
    def addBook(self, book):
        self.books.append(book)
    
    def listBooks(self):
        return [f"{book.title} by {book.author}"for book in self.books]

class Book:
    def __init__(self, title, author):
        self.title = title
        self.author = author

library = Library('Central Library')

books = [Book('Atomic Habits', 'James Clear'), Book('The Alchemist', 'Paulo Coelho'), Book('Rich Dad Poor Dad', 'Robert T. Kiyosaki')]

for book in books:
    library.addBook(book)

print(library.name)
for book in library.listBooks():
    print(book)