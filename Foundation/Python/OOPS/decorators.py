def addSprinkles(func):
    def wrapper(*args, **kwargs):
        print("*You add sprinkles*")
        func(*args, **kwargs)
    return wrapper

def addFudge(func):
    def wrapper(*args, **kwargs):
        print('/You add Fudge/')
        func(*args, **kwargs)
    return wrapper

@addSprinkles
@addFudge
def getIcecream(flavor):
    print(f'Here is your {flavor} Ice-cream')
    
getIcecream('vanilla')