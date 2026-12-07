
Color color = new Color(1, 555);
Color purple = Color.Purple();
Console.WriteLine($"{color.Values}, {purple.Values}");

public class Color
{
    public (int R, int G, int B) Values { get; private set; } = (0, 0, 0);

    public Color(int r = 0, int g = 0, int b = 0)
    {
        Values = (Math.Clamp(r, 0, 255), Math.Clamp(g, 0, 255), Math.Clamp(b, 0, 255));
    }

    // public (int, int, int) GetValues()
    // {
    //     return _value;
    // }

    public static Color White()
    {
        return new Color(255, 255, 255);
    }
    public static Color Black() => new Color(0, 0, 0);
    public static Color Red() => new Color(255, 0, 0);
    public static Color Orange() => new Color(255, 165, 0);
    public static Color Yellow() => new Color(255, 255, 0);
    public static Color Green() => new Color(0, 255, 0);
    public static Color Blue() => new Color(0, 0, 255);
    public static Color Purple() => new Color(128, 0, 128);
}