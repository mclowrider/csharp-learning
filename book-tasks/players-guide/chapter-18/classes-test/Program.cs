
Score first = new("Lev Abalkin", 133000, 39);
Score second = new();

if (first.EarnedStar() || second.EarnedStar())
    Console.WriteLine("You earned a star!");










class Score
{
    public string _name;
    public int _points;
    public int _level;

    public Score()
    {
        _name = "Unknown";
        _points = 0;
        _level = 1;
    }
    public Score(string name, int points, int level)
    {
        _name = name;
        _points = points;
        _level = level;
    }

    public bool EarnedStar() => (_points / _level) > 1000;
}