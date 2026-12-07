#!/usr/bin/env dotnet

Console.Write("Enter Your Name : ");
string name = Console.ReadLine();

Console.Write("Enter Age : ");
int age = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Name : {name} | Age : {age}");