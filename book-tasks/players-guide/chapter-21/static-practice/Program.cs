
Scoring player1 = new();
Console.WriteLine("What's the score? ");
player1.PlayerPoints = Convert.ToInt32(Console.ReadLine());
if (player1.HasPerfectScore()) Console.WriteLine("[PERFECT!]");
else Console.WriteLine("Congratulations!");
Scoring player2 = Scoring.Create(12333);

public class Scoring
{
    private static readonly int PointThresholdPerfect = 40_000;
    public int PlayerPoints { get; set;}
    private static readonly string? s = null;

    public Scoring()
    {
    }

    public string? Retunrer()
    {
        return s ?? "Null value"; 
    }
    public static Scoring Create(int points)
    {
        return new Scoring(){PlayerPoints = points};
    }
    
    public bool HasPerfectScore()
    {
        if (PlayerPoints >= PointThresholdPerfect)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}