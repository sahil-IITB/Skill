class Company:
    class Employee:
        def __init__(self, name, designation):
            self.name = name
            self.designation = designation
            
        def getDetails(self):
            return f"{self.name} | {self.designation}"

    def __init__(self, companyName):
        self.companyName = companyName
        self.employees = []
    
    def addEmployee(self, name, designation):
        newEmployee = self.Employee(name, designation)
        self.employees.append(newEmployee)
    
    def listEmployees(self):
        return [employee.getDetails() for employee in self.employees]


company = Company('Amazon')
print(company.companyName)

company.addEmployee('Sahil', 'Manager')
company.addEmployee('Steve', 'Cook')
company.addEmployee('Lara', 'Cashier')

for employee in company.listEmployees():
    print(employee)
    
company2 = Company('Google')
print(company2.companyName)

company2.addEmployee('Drew', 'Manager')
company2.addEmployee('Margret', 'Sales Head')

for employee in company2.listEmployees():
    print(employee)