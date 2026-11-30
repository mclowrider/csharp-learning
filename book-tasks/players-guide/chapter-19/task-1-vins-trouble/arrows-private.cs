using System.ComponentModel;

/*
• Define a new Arrow class with fields for arrowhead type, fletching type, and length. (Hint:
arrowhead types and fletching types might be good enumerations.)
• Allow a user to pick the arrowhead, fletching type, and length and then create a new Arrow instance.
• Add a GetCost method that returns its cost as a float based on the numbers below, and use this
to display the arrow’s cost

His costs are as follows: For arrowheads, steel costs 10 gold, wood costs 3 gold, and obsidian costs 5 gold.
For fletching, plastic costs 10 gold, turkey feathers cost 5 gold, and goose feathers cost 3 gold. For the
shaft, the price depends on the length: 0.05 gold per centimeter.
*/

int length;
ArrowheadMaterial arrowhead;
FletchingMaterial fletching;
ConsoleKeyInfo choice;


Console.WriteLine("What kind of arrow do you wish to make?\nEnter the length of the arrow (60-100): ");
length = Convert.ToInt32(Console.ReadLine());
length = Math.Clamp(length, 60, 100);

while (true){
    Console.WriteLine("Choose the arrowhead material: \n[A] Steel (10 gold)    [B]Wood (3 gold)    [C]Obsidian (5 gold)");
    choice = Console.ReadKey(true);

    bool optionA = choice.Key == ConsoleKey.A;
    bool optionB = choice.Key == ConsoleKey.B;
    bool optionC = choice.Key == ConsoleKey.C;

    if (optionA) arrowhead = ArrowheadMaterial.Steel;
    else if (optionB) arrowhead = ArrowheadMaterial.Wood;
    else if (optionC) arrowhead = ArrowheadMaterial.Obsidian;
    else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
    break;
}

while (true){
    Console.WriteLine("Choose the fletching material: \n[A] Plastic (10 gold)    [B]Goose Feathers (3 gold)    [C]Turkey Feathers (5 gold)");
    choice = Console.ReadKey(true);

    bool optionA = choice.Key == ConsoleKey.A;
    bool optionB = choice.Key == ConsoleKey.B;
    bool optionC = choice.Key == ConsoleKey.C;

    if (optionA) fletching = FletchingMaterial.Plastic;
    else if (optionB) fletching = FletchingMaterial.GooseFeathers;
    else if (optionC) fletching = FletchingMaterial.TurkeyFeathers;
    else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
    break;
}

Arrow userArrow = new(length, arrowhead, fletching);
Console.WriteLine($"Your arrow's parameters:\nLength — {userArrow.GetLength()}\nArrowhead material — {userArrow.GetArrowheadMaterial()}\nFletching material — {userArrow.GetFletchingMaterial()}");
Console.WriteLine($"Total cost: [{userArrow.GetCost()} gold].");


public class Arrow
{
    
    private int _arrowShaftLength;
    private ArrowheadMaterial _arrowheadMaterial;
    private FletchingMaterial _fletchingMaterial;

    public Arrow()
    {
    }

    public Arrow (int arrowShaftLength, ArrowheadMaterial arrowheadMaterial, FletchingMaterial fletchingMaterial)
    {
        _arrowShaftLength = arrowShaftLength;
        _arrowheadMaterial = arrowheadMaterial;
        _fletchingMaterial = fletchingMaterial;
    }


    public int GetLength() => _arrowShaftLength;
    public ArrowheadMaterial GetArrowheadMaterial() => _arrowheadMaterial;
    public FletchingMaterial GetFletchingMaterial() => _fletchingMaterial;

    public float GetCost()
    {
        float totalPrice = 0;

        _arrowShaftLength = Math.Clamp(_arrowShaftLength, 60, 100);
        totalPrice = totalPrice + (float)(_arrowShaftLength * 0.05);

        switch (_arrowheadMaterial)
        {
            case ArrowheadMaterial.Steel:
                totalPrice += 10;
                break;
            case ArrowheadMaterial.Wood:
                totalPrice += 3;
                break;
            case ArrowheadMaterial.Obsidian:
                totalPrice += 5;
                break;
        }

        switch (_fletchingMaterial)
        {
            case FletchingMaterial.Plastic:
                totalPrice += 10;
                break;
            case FletchingMaterial.GooseFeathers:
                totalPrice += 3;
                break;
            case FletchingMaterial.TurkeyFeathers:
                totalPrice += 5;
                break;
        }
        return totalPrice;
    }

}

public enum ArrowheadMaterial { Steel, Wood, Obsidian };
public enum FletchingMaterial { Plastic, [Description("Goose Feathers")]GooseFeathers, [Description("Turkey Feathers")]TurkeyFeathers};