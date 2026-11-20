public class Card
{
    public float x;
    public float y;
    public void Use(Player target)
    {
        target.Points += x;
        target.Mult += y;
    }
}