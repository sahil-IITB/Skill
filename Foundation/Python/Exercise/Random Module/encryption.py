import random
import string

chars = ' ' + string.punctuation + string.digits + string.ascii_letters
chars = list(chars)
key = chars.copy()

random.shuffle(key)

print(f"Chars : {chars}")
print(f"Key : {key}")

plain_text = input('Enter a message to encrpyt : ')
cipher_text = ""

# Encrypt

for letter in plain_text:
    idx = chars.index(letter)
    cipher_text += key[idx]
    
print(f'Original Message : {plain_text}')
print(f'Encrypted Message : {cipher_text}')

# Decrypt
decrypt_msg = ""

for letter in cipher_text:
    idx = key.index(letter)
    decrypt_msg += chars[idx]

print(f'Decrypted Message : {decrypt_msg}')