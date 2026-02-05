namespace ConsoleApp18.Tasks.Task2;

public class Tea : Beverage
{
    public Tea()
    {
        Description = "Чай";
    }
    public override double Cost()
    {
        return 40;
    }
}