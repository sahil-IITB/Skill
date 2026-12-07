class Employee:
    def __init__(self, name, designation):
        self.name = name
        self.designation = designation
        
    def getInfo(self):
        return f"{self.name} | {self.designation}"
    
    @staticmethod
    def isValidDesignation(designation):
        validDesignations = ['Manager', 'Cook', 'Cashier']
        return designation in validDesignations
    

employee1 = Employee('Sahil', 'Manager')
employee2 = Employee('Jane', 'Cashier')
employee3 = Employee('Jake', 'Cook')

print(employee1.getInfo())
print(employee2.getInfo())
print(employee3.getInfo())

print(Employee.isValidDesignation('Rocket'))