Console.Write("Enter a sentence : ");
string sentence = Console.ReadLine();

void print<T>(T s)
{
    Console.WriteLine(s);
}

sentence = sentence.Trim();
print(sentence);

sentence = sentence.ToUpper();
print(sentence);

sentence = sentence.ToLower();
print(sentence);

Console.Write("Enter a word to replace : ");
string word = Console.ReadLine();

Console.Write("Enter a word to be replace with : ");
string replace = Console.ReadLine();

sentence = sentence.Replace(word, replace);
print(sentence);

print(sentence.Contains(replace));

print(sentence.StartsWith(" "));
print(sentence.EndsWith("."));