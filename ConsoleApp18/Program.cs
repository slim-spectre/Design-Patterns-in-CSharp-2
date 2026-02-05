using ConsoleApp18.Tasks;
using ConsoleApp18.Tasks.Task1;
using ConsoleApp18.Tasks.Task2;
using ConsoleApp18.Tasks.Task3;
using ConsoleApp18.Tasks.Task4;


Console.WriteLine("Виберіть завдання (1–6):");
var choice = Console.ReadLine();

switch (choice)
{
    case "1": Task1.Run(); break;
    case "2": Task2.Run(); break;
    case "3": Task3.Run(); break;
    case "4": Task4.Run(); break;
    
    default:
        Console.WriteLine("Невідоме завдання");
        break;
};