namespace ConsoleApp18.Tasks.Task2;

public class ChocolateDecorator : CondimentDecorator
{
    public ChocolateDecorator(Beverage beverage) : base(beverage){}
    
    public override string Description => _beverage.Description + ",Chocolate";
    public override double Cost() => _beverage.Cost() + 20;
}