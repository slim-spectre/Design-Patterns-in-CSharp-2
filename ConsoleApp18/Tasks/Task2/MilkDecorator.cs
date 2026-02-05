namespace ConsoleApp18.Tasks.Task2;

public class MilkDecorator : CondimentDecorator
{
    public MilkDecorator(Beverage beverage)  : base(beverage)
    {}

    public override double Cost() => _beverage.Cost() + 15;
    public override string Description => _beverage.Description + ",Milk"; 
    
}