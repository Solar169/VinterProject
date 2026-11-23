public class Card
{
    public float x = 0;
    public float y = 0;
    public void Use(Player target)
    {
        target.Points += x;
        target.Mult += y;
    }

    
}