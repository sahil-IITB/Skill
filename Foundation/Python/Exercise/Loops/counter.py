import time

t = int(input("Enter the time in seconds: "))

for x in range(t, 0, -1):
    seconds = x % 60
    minutes = x // 60 % 60
    hours = x // 3600
    print(f"{hours:02d}:{minutes:02d}:{seconds:02d}")
    time.sleep(1)

print("Times Up!!!")