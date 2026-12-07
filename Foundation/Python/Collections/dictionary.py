capitals = {
    "USA":"Washington D.C.",
    "India":"New Delhi",
    "China":"Beijing",
    "Russia": "Moscow"
}

# print(dir(capitals))
# print(help(capitals))

print(capitals.get('USA'))

if capitals.get('India'):
    print('Capital Exists!')
else:
    print('Capital does not Exist!')
    
capitals.update({'Germany' : 'Berlin'})
capitals.update({'USA' : 'Detroit'})
print(capitals)

capitals.pop('China')
print(capitals)

capitals.popitem()
print(capitals)

keys = capitals.keys()
print(keys)

for key in capitals.keys():
    print(key)
    
values = capitals.values()
print(values)

for value in values:
    print(value)
    
items = capitals.items()
print(items)

for key, value in capitals.items():
    print(f"{key}\t:\t{value}")

capitals.clear()
print(capitals)