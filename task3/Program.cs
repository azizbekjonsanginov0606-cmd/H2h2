// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using task3;

Author author = new("Azizbek", 20, "Tajikistan");
System.Console.WriteLine(author.GetName());
author.CelebrateBirthday();
System.Console.WriteLine(author.GetAge());
System.Console.WriteLine(author.GetNationality());
author.Introduce();