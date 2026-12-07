temp = float(input("Enter the temperature : "))
unit = input("Enter the unit of temperature (C or F) : ")

conversion_factor = 9 / 5

if unit == "C":
    converted_temp = (temp * conversion_factor) + 32
    print(f"{temp}°C is equal to {round(converted_temp, 2)}°F")
elif unit == "F":
    converted_temp = (temp - 32) / conversion_factor
    print(f"{temp}°F is equal to {round(converted_temp, 2)}°C")
else:
    print("Invalid unit. Please enter 'C' or 'F'.")