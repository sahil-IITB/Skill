Console.Write("Enter a Sentence : ");
string sentence = Console.ReadLine() ?? "";

sentence = sentence.Trim();
sentence = sentence.ToLower();

Console.Write(sentence.Contains("the"));
Console.Write(sentence.StartsWith("the"));
Console.Write(sentence.EndsWith("the"));
sentence = sentence.Replace(" ", "_");

Console.WriteLine(sentence);