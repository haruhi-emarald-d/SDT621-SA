Console.WriteLine("Welcome to the Structure of a C# Program Demo!");
Console.WriteLine("Enter your name:");

var name = Console.ReadLine();

Console.WriteLine($"Hello {name}!");

Console.WriteLine("Program Structure Demonstrated:\n" +
    "1. using System : imports functionality\n" +
    "2. namespace : organizes code\n" +
    "3. class Program : container for code\n" +
    "4. Main() : entry point of program \n" +
    "5. Comments : explain logic and documentation\n"
    );

Console.WriteLine("Program executed successfully!");
Console.ReadKey();