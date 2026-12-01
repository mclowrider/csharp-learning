using System.ComponentModel;

ConsoleKeyInfo choice;
Arrow userArrow = new();

Console.WriteLine("Greetings. Do you wish to make your own arrow or use one of the presets?\t[A]Make arrow\t[B]Use presets");
while (true){


    choice = Console.ReadKey(true);
    bool option1 = choice.Key == ConsoleKey.A;
    bool option2 = choice.Key == ConsoleKey.B;

    if (option1){

        Console.WriteLine("What kind of arrow do you wish to make?\nEnter the length of the arrow (60-100): ");
        userArrow.ArrowShaftLengthGS = Convert.ToInt32(Console.ReadLine());
        userArrow.ArrowShaftLengthGS = Math.Clamp(userArrow.ArrowShaftLengthGS, 60, 100);

        Console.WriteLine("Choose the arrowhead material: \n[A] Steel (10 gold)    [B]Wood (3 gold)    [C]Obsidian (5 gold)");
        while (true){
            choice = Console.ReadKey(true);

            bool optionA = choice.Key == ConsoleKey.A;
            bool optionB = choice.Key == ConsoleKey.B;
            bool optionC = choice.Key == ConsoleKey.C;

            if (optionA) userArrow.ArrowheadMaterialGS = ArrowheadMaterial.Steel;
            else if (optionB) userArrow.ArrowheadMaterialGS = ArrowheadMaterial.Wood;
            else if (optionC) userArrow.ArrowheadMaterialGS = ArrowheadMaterial.Obsidian;
            else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
            break;
        }

        Console.WriteLine("Choose the fletching material: \n[A] Plastic (10 gold)    [B]Goose Feathers (3 gold)    [C]Turkey Feathers (5 gold)");
        while (true){
            choice = Console.ReadKey(true);

            bool optionA = choice.Key == ConsoleKey.A;
            bool optionB = choice.Key == ConsoleKey.B;
            bool optionC = choice.Key == ConsoleKey.C;

            if (optionA) userArrow.FLetchingMaterialGS = FletchingMaterial.Plastic;
            else if (optionB) userArrow.FLetchingMaterialGS = FletchingMaterial.GooseFeathers;
            else if (optionC) userArrow.FLetchingMaterialGS = FletchingMaterial.TurkeyFeathers;
            else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
            break;
        }

    }

    // ************
    // ************
    // PRESET ARROWS
    else if (option2)
    {   
        Console.WriteLine("Which arrow do you wish to purchase?\t[A]Beginner\t[B]Marksman\t[C]Elite");
        while (true){
    
            choice = Console.ReadKey(true);

            bool optionA = choice.Key == ConsoleKey.A;
            bool optionB = choice.Key == ConsoleKey.B;
            bool optionC = choice.Key == ConsoleKey.C;

            if (optionA) 
            {
                Arrow userArrowC = Arrow.CreateBeginner();
                userArrow = userArrowC;
            }
            else if (optionB) 
            {
                Arrow userArrowC = Arrow.CreateMarksman();
                userArrow = userArrowC;
            }
            else if (optionC) 
            {
                Arrow userArrowC = Arrow.CreateElite();
                userArrow = userArrowC;
            }
            else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
            break;
        }
    
    }
    else{Console.WriteLine("Invalid input. Please, try again."); continue;}
    Console.WriteLine($"Your arrow's parameters:\nLength — {userArrow.ArrowShaftLengthGS}\nArrowhead material — {userArrow.ArrowheadMaterialGS}\nFletching material — {userArrow.FLetchingMaterialGS}");
    Console.WriteLine($"Total cost: [{userArrow.GetCost()} gold].");
    break;

}




/*
• The Elite Arrow is made from a steel arrowhead, plastic fletching, and a 95 cm shaft.
• The Beginner Arrow is made from a wood arrowhead, goose feathers, and a 75 cm shaft.
• The Marksman Arrow is made from a steel arrowhead, goose feathers, and a 65 cm shaft
*/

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

    public static Arrow CreateElite()
    {
        return new Arrow(){ArrowShaftLengthGS = 95, ArrowheadMaterialGS = ArrowheadMaterial.Steel, FLetchingMaterialGS = FletchingMaterial.Plastic};
    }
    public static Arrow CreateBeginner()
    {
        return new Arrow(){ArrowShaftLengthGS = 75, ArrowheadMaterialGS = ArrowheadMaterial.Wood, FLetchingMaterialGS = FletchingMaterial.GooseFeathers};
    }
    public static Arrow CreateMarksman()
    {
        return new Arrow(){ArrowShaftLengthGS = 65, ArrowheadMaterialGS = ArrowheadMaterial.Steel, FLetchingMaterialGS = FletchingMaterial.GooseFeathers};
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