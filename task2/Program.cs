// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using task2;

User user=new();
user.FirstName="Azizbek";
user.LastName="Sanginov";
user.UserName="Azizbek0606";
user.Password="200606";
Console.WriteLine("login:");
user.Login(Console.ReadLine(),Console.ReadLine());
Console.WriteLine(user.GetFullInfo());