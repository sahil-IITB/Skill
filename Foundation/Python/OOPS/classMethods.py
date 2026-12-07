class Student:
    count = 0
    totalGpa = 0
    def __init__(self, name, gpa):
        self.name = name
        self.gpa = gpa
        Student.count += 1
        Student.totalGpa += gpa
        
    def getInfo(self):
        return f"{self.name} | {self.gpa}"
    
    @classmethod
    def getCount(cls):
        return f"Total No of students {cls.count}"
    
    @classmethod
    def averageGPA(cls):
        if cls.count == 0:
            return 0
        else:
            return f"Average Gpa : {cls.totalGpa / cls.count}"

print(Student.getCount())
print(Student.averageGPA())

student1 = Student('Sahil', 9.8)
student2 = Student('Jane', 8.3)
student3 = Student('Jake', 7.8)

print(Student.getCount())
print(Student.averageGPA())