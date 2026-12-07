def add(*args):
    total = 0
    for arg in args:
        total += arg
    return total

print(add(1,2,3))

def display_name(*args):
    for arg in args:
        print(arg, end=' ')
    print()
        
display_name('SpongBob', 'Squarepants')
display_name('Dr.', 'SpongBob', 'Squarepants')
display_name('Dr.', 'SpongBob', 'Dev', 'Squarepants')
display_name('Dr.', 'SpongBob', 'Dev', 'Squarepants', 'III')

def printAddress(**kwargs):
    for key, value in kwargs.items():
        print(f'{key} : {value}')

printAddress(locality='Powai', 
            city='Mumbai',
            state='Maharashtra',
            pincode=400076)