x = float(input("Enter the first number (x): "))
y = float(input("Enter the second number (y): "))

operation = input("Enter the operation (+, -, *, /, ^, %, //): ")

match operation:
    case "+":
        result = x + y
        print(f"The result of {x} + {y} is: {result}")
    case "-":
        result = x - y
        print(f"The result of {x} - {y} is: {result}")
    case "*":
        result = x * y
        print(f"The result of {x} * {y} is: {result}")
    case "/":
        if y != 0:
            result = x / y
            print(f"The result of {x} / {y} is: {result}")
        else:
            print("Error: Division by zero is not allowed.")
    case "^":
        result = x ** y
        print(f"The result of {x} ^ {y} is: {result}")
    case "%":
        if y != 0:
            result = x % y
            print(f"The result of {x} % {y} is: {result}")
        else:
            print("Error: Modulus by zero is not allowed.")
    case "//":
        if y != 0:
            result = x // y
            print(f"The result of {x} // {y} is: {result}")
        else:
            print("Error: Floor division by zero is not allowed.")
    case _:
        print("Error: Invalid operation. Please enter one of the following: +, -, *, /, ^, %, //.")        
