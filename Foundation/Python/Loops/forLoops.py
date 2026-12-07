for x in reversed(range(1, 11)):
    print(x)

print("Finished counting from 1 to 10.")

credit_card = "1234-5678-9012-3456"

for x in credit_card:
    if x == "-":
        continue
    print(x)