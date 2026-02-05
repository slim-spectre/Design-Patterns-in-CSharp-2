namespace ConsoleApp18.Tasks.Task2;

public class Task2
{
    public static void Run()
    {
        Beverage myBev =
                new MilkDecorator(
                    new SugarDecorator(
                        new Espresso()
                    )
                );
        Console.WriteLine(myBev.Description);
        Console.WriteLine(myBev.Cost());
    }
}