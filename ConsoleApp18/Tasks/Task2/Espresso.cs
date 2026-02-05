namespace ConsoleApp18.Tasks.Task2;

public class Espresso : Beverage
{
    public Espresso()
    {
        Description = "Еспресо";
    }

    public override double Cost()
    {
        return 60;
    }
}