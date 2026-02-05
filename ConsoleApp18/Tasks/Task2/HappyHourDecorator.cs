namespace ConsoleApp18.Tasks.Task2;

public class HappyHourDecorator : CondimentDecorator
{
    public HappyHourDecorator(Beverage beverage) : base(beverage){}
    
    public override double Cost()
    {
        var baseCost = _beverage.Cost();
        return baseCost * 0.9;
    }
    public override string Description { get => _beverage.Description; }

}