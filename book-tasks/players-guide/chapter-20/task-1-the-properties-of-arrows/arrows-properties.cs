using System.ComponentModel;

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
Console.WriteLine($"Your arrow's parameters:\nLength — {userArrow.ArrowShaftLengthGS}\nArrowhead material — {userArrow.ArrowheadMaterialGS}\nFletching material — {userArrow.FLetchingMaterialGS}");
Console.WriteLine($"Total cost: [{userArrow.GetCost()} gold].");


public class Arrow
{

    public Arrow()
    {
    }

    public Arrow (int arrowShaftLength, ArrowheadMaterial arrowheadMaterial, FletchingMaterial fletchingMaterial)
    {
        ArrowShaftLengthGS = arrowShaftLength;
        ArrowheadMaterialGS = arrowheadMaterial;
        FLetchingMaterialGS = fletchingMaterial;
    }


    public int ArrowShaftLengthGS { get; set; }
    public ArrowheadMaterial ArrowheadMaterialGS { get; set; }
    public FletchingMaterial FLetchingMaterialGS { get; set; }

    public float GetCost()
    {
        float totalPrice = 0;

        ArrowShaftLengthGS = Math.Clamp(ArrowShaftLengthGS, 60, 100);
        totalPrice = totalPrice + (float)(ArrowShaftLengthGS * 0.05);

        switch (ArrowheadMaterialGS)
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

        switch (FLetchingMaterialGS)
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