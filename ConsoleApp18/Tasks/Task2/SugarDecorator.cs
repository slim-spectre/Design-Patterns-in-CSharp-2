namespace ConsoleApp18.Tasks.Task2;

public class SugarDecorator : CondimentDecorator
{
    public SugarDecorator(Beverage beverage) : base(beverage){}

    public override string Description => _beverage.Description + ",Sugar";
    public override double Cost() => _beverage.Cost() + 5;
}