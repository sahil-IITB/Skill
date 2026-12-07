weight = float(input("Enter your weight : "))
unit = input("Enter the unit of weight (kg or lb) : ")
converter = 2.20462

if unit == "kg":
    converted_weight = weight * converter
    print(f"{weight} kg is equal to {round(converted_weight, 2)} lb")
elif unit == "lb":
    converted_weight = weight / converter
    print(f"{weight} lb is equal to {round(converted_weight, 2)} kg")
else:
    print("Invalid unit. Please enter 'kg' or 'lb'.")