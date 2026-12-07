
/* Each card has a color
(red, green, blue, yellow) 
and a rank (the numbers 1 through 10, followed by the symbols $, %, ^, and &).*/

Card joker = new(Color.Red, Rank.Ampersand);
Card random = Card.Randomize();
Card random1 = Card.Randomize();
Card random2 = Card.Randomize();
Card random3 = Card.Randomize();
Card random4 = Card.Randomize();
Console.WriteLine($"Your card is The {joker.CardColor} {joker.CardRank}. {joker.GetMast()}");

Card[] randoms = [ random, random1, random2, random3, random4 ];
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"The next random card is The {randoms[i].CardColor} {randoms[i].CardRank}. {randoms[i].GetMast()}");
}

public class Card
{
    public Color CardColor { get; private set; } = default;
    public Rank CardRank { get; private set; } = default;
    public Card()
    {
    }
    public Card(Color c, Rank r)
    {
        CardColor = c;
        CardRank = r;
    }
    public static Card Randomize()
    {
        Color c = (Color)Random.Shared.Next(0, 3);
        Rank r = (Rank)Random.Shared.Next(1, 14);
        return new Card(c, r);
    }
    public string? GetMast()
    {
        if (CardRank <= (Rank)10)
        {
            return "This is not a face card.";
        }
        else if (CardRank > (Rank)10)
        {
            return "This is a face card.";
        }
        return null;
    }

}



public enum Color { Red, Green, Blue, Yellow };
public enum Rank { One = 1, Two = 2, Three = 3, Four = 4, Five = 5, Six = 6, Seven = 7, Eight = 8, Nine = 9, Ten = 10, Dollar = 11, Percent = 12, Caret = 13, Ampersand = 14 }