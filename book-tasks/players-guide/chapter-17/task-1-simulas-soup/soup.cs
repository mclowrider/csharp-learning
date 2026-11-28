/*
• Define enumerations for the three variations on food: type (soup, stew, gumbo), main ingredient
(mushrooms, chicken, carrots, potatoes), and seasoning (spicy, salty, sweet).
• Make a tuple variable to represent a soup composed of the three above enumeration types.
• Let the user pick a type, main ingredient, and seasoning from the allowed choices and fill the tuple
with the results. Hint: You could give the user a menu to pick from or simply compare the user’s
text input against specific strings to determine which enumeration value represents their choice.
• When done, display the contents of the soup tuple variable in a format like “Sweet Chicken Gumbo.”
Hint: You don’t need to convert the enumeration value back to a string. Simply displaying an
enumeration value with Write or WriteLine will display the name of the enumeration value
*/


FoodType currentType;
MainIngredient currentIngredient; 
Seasoning currentSeasoning;


while (true)
{
    Console.WriteLine("Pick the type of dish you want: [A]Soup  [B]Stew  [C]Gumbo");
    ConsoleKeyInfo choice = Console.ReadKey(true);
    if (choice.Key == ConsoleKey.A){
        currentType = FoodType.Soup; break;}
    else if (choice.Key == ConsoleKey.B){
        currentType = FoodType.Stew; break;}
    else if (choice.Key == ConsoleKey.C){
        currentType = FoodType.Gumbo; break;}
    else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
}

while (true)
{
    Console.WriteLine("Pick the main ingredient: [A]Mushroom  [B]Chicken  [C]Carrot  [D]Potato");
    ConsoleKeyInfo choice = Console.ReadKey(true);
    if (choice.Key == ConsoleKey.A){
        currentIngredient = MainIngredient.Mushroom; break;}
    else if (choice.Key == ConsoleKey.B){
        currentIngredient = MainIngredient.Chicken; break;}
    else if (choice.Key == ConsoleKey.C){
        currentIngredient = MainIngredient.Carrot; break;}
    else if (choice.Key == ConsoleKey.D){
        currentIngredient = MainIngredient.Potato; break;}
    else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
}

while (true)
{
    Console.WriteLine("Pick the seasoning: [A]Spicy  [B]Salty  [C]Sweet");
    ConsoleKeyInfo choice = Console.ReadKey(true);
    if (choice.Key == ConsoleKey.A){
        currentSeasoning = Seasoning.Spicy; break;}
    else if (choice.Key == ConsoleKey.B){
        currentSeasoning = Seasoning.Salty; break;}
    else if (choice.Key == ConsoleKey.C){
        currentSeasoning = Seasoning.Sweet; break;}
    else {Console.WriteLine("Invalid input. Please, try again. "); continue;}
}


var soup = (currentType, currentIngredient, currentSeasoning);
Console.WriteLine($"You get a {soup.currentSeasoning} {soup.currentIngredient} {soup.currentType}!");




enum FoodType { Soup, Stew, Gumbo };
enum MainIngredient { Mushroom, Chicken, Carrot, Potato };
enum Seasoning { Spicy, Salty, Sweet };
